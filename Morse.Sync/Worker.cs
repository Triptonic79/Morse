using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Morse.Core.Enums;
using Morse.Core.Models.Company;
using Morse.Core.Models.Global;
using Morse.Core.Models.Vessel;
using Morse.Infrastructure.Data;

namespace Morse.Sync;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public Worker(
        ILogger<Worker> logger,
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        HttpClient httpClient)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _httpClient = httpClient;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalMinutes = _configuration.GetValue("Sync:SyncIntervalMinutes", 5);
        var cloudApiUrl = _configuration["Sync:CloudApiUrl"];

        if (string.IsNullOrEmpty(cloudApiUrl))
        {
            _logger.LogError("Sync:CloudApiUrl is not configured. Sync worker will not run.");
            return;
        }

        _httpClient.BaseAddress = new Uri(cloudApiUrl);
        _logger.LogInformation("Sync worker started. Interval: {Interval}min, Cloud: {Url}", intervalMinutes, cloudApiUrl);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunSyncCycle(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sync cycle failed");
            }

            await Task.Delay(TimeSpan.FromMinutes(intervalMinutes), stoppingToken);
        }
    }

    private async Task RunSyncCycle(CancellationToken ct)
    {
        _logger.LogInformation("Starting sync cycle at {Time}", DateTimeOffset.Now);

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MorseDbContext>();

        await PushPendingChanges(db, ct);
        await PullFromCloud<CompanyEntity>(db, "api/company", db.Companies, ct);
        await PullFromCloud<VesselEntity>(db, "api/vessel", db.Vessels, ct);
        await PullFromCloud<Permission>(db, "api/global/permissions", db.Permissions, ct);

        _logger.LogInformation("Sync cycle completed at {Time}", DateTimeOffset.Now);
    }

    private async Task PushPendingChanges(MorseDbContext db, CancellationToken ct)
    {
        var pendingVessels = await db.Vessels
            .Where(v => v.SyncStatus == SyncStatus.Pending)
            .ToListAsync(ct);

        foreach (var vessel in pendingVessels)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/vessel/sync", vessel, ct);
                if (response.IsSuccessStatusCode)
                {
                    vessel.SyncStatus = SyncStatus.Synced;
                    vessel.SyncedAt = DateTime.UtcNow;
                    vessel.SyncedBy = "sync-worker";
                    _logger.LogInformation("Pushed vessel {Name} to cloud", vessel.Name);
                }
                else
                {
                    vessel.SyncStatus = SyncStatus.Failed;
                    _logger.LogWarning("Failed to push vessel {Name}: {Status}", vessel.Name, response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                vessel.SyncStatus = SyncStatus.Failed;
                _logger.LogError(ex, "Error pushing vessel {Name}", vessel.Name);
            }
        }

        if (pendingVessels.Count > 0)
            await db.SaveChangesAsync(ct);
    }

    private async Task PullFromCloud<T>(MorseDbContext db, string endpoint, DbSet<T> dbSet, CancellationToken ct) where T : Core.Models.BaseEntity
    {
        try
        {
            var entities = await _httpClient.GetFromJsonAsync<List<T>>(endpoint, ct);
            if (entities is null) return;

            foreach (var entity in entities)
            {
                var existing = await dbSet.FindAsync(new object[] { entity.Id }, ct);
                if (existing is null)
                {
                    entity.SyncStatus = SyncStatus.Synced;
                    entity.SyncedAt = DateTime.UtcNow;
                    entity.SyncedBy = "sync-worker";
                    await dbSet.AddAsync(entity, ct);
                    _logger.LogInformation("Pulled new {Type} {Id} from cloud", typeof(T).Name, entity.Id);
                }
                else if (existing.SyncStatus == SyncStatus.Pending)
                {
                    // Local has pending changes and cloud also changed - conflict
                    existing.SyncStatus = SyncStatus.Conflict;
                    _logger.LogWarning(
                        "Conflict detected for {Type} {Id}: local pending vs cloud update. Marking as conflict.",
                        typeof(T).Name, entity.Id);
                }
                else if (entity.UpdatedAt > existing.UpdatedAt)
                {
                    db.Entry(existing).CurrentValues.SetValues(entity);
                    existing.SyncStatus = SyncStatus.Synced;
                    existing.SyncedAt = DateTime.UtcNow;
                    existing.SyncedBy = "sync-worker";
                    _logger.LogInformation("Updated {Type} {Id} from cloud", typeof(T).Name, entity.Id);
                }
            }

            await db.SaveChangesAsync(ct);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Could not reach cloud API for {Endpoint}. Will retry next cycle.", endpoint);
        }
    }
}
