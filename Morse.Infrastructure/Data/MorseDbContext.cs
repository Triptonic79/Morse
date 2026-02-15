using Microsoft.EntityFrameworkCore;
using Morse.Core.Enums;
using Morse.Core.Models.Auth;
using Morse.Core.Models.Company;
using Morse.Core.Models.Global;
using Morse.Core.Models.Vessel;

namespace Morse.Infrastructure.Data;

public class MorseDbContext : DbContext
{
    public MorseDbContext(DbContextOptions<MorseDbContext> options) : base(options) { }

    public DbSet<PasTenant> PasTenants => Set<PasTenant>();
    public DbSet<CompanyEntity> Companies => Set<CompanyEntity>();
    public DbSet<VesselEntity> Vessels => Set<VesselEntity>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserEntity> Users => Set<UserEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MorseDbContext).Assembly);

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        var pasId = new Guid("00000000-0000-0000-0000-000000000001");
        var companyId = new Guid("00000000-0000-0000-0000-000000000002");
        var vesselId = new Guid("00000000-0000-0000-0000-000000000003");

        modelBuilder.Entity<PasTenant>().HasData(new PasTenant
        {
            Id = pasId,
            Name = "Prevention At Sea",
            LicenseKey = "PAS-LICENSE-001",
            LicenseExpiry = new DateTime(2027, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            IsActive = true,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = "system",
            SyncStatus = SyncStatus.Synced
        });

        modelBuilder.Entity<CompanyEntity>().HasData(new CompanyEntity
        {
            Id = companyId,
            PasTenantId = pasId,
            Name = "Olympus Maritime Corp",
            IMOCompanyNumber = "IMO1234567",
            Country = "Greece",
            IsActive = true,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = "system",
            SyncStatus = SyncStatus.Synced
        });

        modelBuilder.Entity<VesselEntity>().HasData(new VesselEntity
        {
            Id = vesselId,
            CompanyId = companyId,
            Name = "MV Poseidon",
            IMONumber = "VESSEL_TEST_001",
            CallSign = "SV1POS",
            Flag = "Greece",
            VesselType = "Bulk Carrier",
            GrossTonnage = 45000,
            IsActive = true,
            HasOfflineInstall = true,
            OfflineInstallVersion = "1.0.0",
            LastSyncAt = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = "system",
            SyncStatus = SyncStatus.Synced
        });

        // Seed admin user (password: Admin123!)
        modelBuilder.Entity<UserEntity>().HasData(new UserEntity
        {
            Id = new Guid("00000000-0000-0000-0000-000000000100"),
            Username = "admin",
            Email = "admin@morse.pas",
            PasswordHash = "1756899bc823cc2362fcf66aa9b2085e49dfe82185cb86b4894f949bcf9a8b84",
            Role = "admin",
            IsActive = true,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = "system",
            SyncStatus = SyncStatus.Synced
        });

        modelBuilder.Entity<Permission>().HasData(
            new Permission
            {
                Id = new Guid("00000000-0000-0000-0000-000000000010"),
                Module = "vessel",
                Action = "read",
                MinimumLevel = TenantLevel.Vessel,
                AvailableOffline = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "system",
                SyncStatus = SyncStatus.Synced
            },
            new Permission
            {
                Id = new Guid("00000000-0000-0000-0000-000000000011"),
                Module = "vessel",
                Action = "write",
                MinimumLevel = TenantLevel.Vessel,
                AvailableOffline = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "system",
                SyncStatus = SyncStatus.Synced
            },
            new Permission
            {
                Id = new Guid("00000000-0000-0000-0000-000000000012"),
                Module = "company",
                Action = "read",
                MinimumLevel = TenantLevel.Company,
                AvailableOffline = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "system",
                SyncStatus = SyncStatus.Synced
            },
            new Permission
            {
                Id = new Guid("00000000-0000-0000-0000-000000000013"),
                Module = "company",
                Action = "write",
                MinimumLevel = TenantLevel.Company,
                AvailableOffline = false,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "system",
                SyncStatus = SyncStatus.Synced
            },
            new Permission
            {
                Id = new Guid("00000000-0000-0000-0000-000000000014"),
                Module = "pas",
                Action = "read",
                MinimumLevel = TenantLevel.PAS,
                AvailableOffline = false,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "system",
                SyncStatus = SyncStatus.Synced
            }
        );
    }
}
