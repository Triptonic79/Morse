using Morse.Core.Models.Company;

namespace Morse.Core.Models.Global;

public class PasTenant : BaseEntity
{
    public string Name { get; set; } = "Prevention At Sea";
    public string LicenseKey { get; set; } = string.Empty;
    public DateTime LicenseExpiry { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<CompanyEntity> Companies { get; set; } = new List<CompanyEntity>();
}
