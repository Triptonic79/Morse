using Morse.Core.Models.Global;
using Morse.Core.Models.Vessel;

namespace Morse.Core.Models.Company;

public class CompanyEntity : BaseEntity
{
    public Guid PasTenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IMOCompanyNumber { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public PasTenant PasTenant { get; set; } = null!;
    public ICollection<VesselEntity> Vessels { get; set; } = new List<VesselEntity>();
}
