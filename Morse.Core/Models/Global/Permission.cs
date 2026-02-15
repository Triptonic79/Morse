using Morse.Core.Enums;

namespace Morse.Core.Models.Global;

public class Permission : BaseEntity
{
    public string Module { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public TenantLevel MinimumLevel { get; set; }
    public bool AvailableOffline { get; set; } = false;
}
