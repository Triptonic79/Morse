using Morse.Core.Models.Company;

namespace Morse.Core.Models.Vessel;

public class VesselEntity : BaseEntity
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IMONumber { get; set; } = string.Empty;
    public string CallSign { get; set; } = string.Empty;
    public string Flag { get; set; } = string.Empty;
    public string VesselType { get; set; } = string.Empty;
    public double GrossTonnage { get; set; }
    public bool IsActive { get; set; } = true;
    public bool HasOfflineInstall { get; set; } = false;
    public DateTime? LastSyncAt { get; set; }
    public string? OfflineInstallVersion { get; set; }
    public CompanyEntity Company { get; set; } = null!;
}
