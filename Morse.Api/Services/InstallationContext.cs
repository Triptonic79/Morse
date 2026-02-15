using Morse.Core.Enums;
using Morse.Core.Interfaces.Services;
using Morse.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Morse.Api.Services;

public class InstallationContext : IInstallationContext
{
    private readonly IConfiguration _configuration;
    private readonly MorseDbContext _dbContext;

    public InstallationContext(IConfiguration configuration, MorseDbContext dbContext)
    {
        _configuration = configuration;
        _dbContext = dbContext;
    }

    public InstallationType InstallationType =>
        _configuration["Environment"] == "Cloud" ? InstallationType.Cloud : InstallationType.Vessel;

    public string? VesselId => _configuration["VesselId"];

    public bool IsCloud => InstallationType == InstallationType.Cloud;

    public bool IsVessel => InstallationType == InstallationType.Vessel;

    public bool CanAccess(string module, string action)
    {
        if (IsCloud)
            return true;

        var permission = _dbContext.Permissions
            .FirstOrDefault(p => p.Module == module && p.Action == action && !p.IsDeleted);

        if (permission is null)
            return false;

        return permission.AvailableOffline;
    }
}
