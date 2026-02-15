using Morse.Core.Enums;

namespace Morse.Core.Interfaces.Services;

public interface IInstallationContext
{
    InstallationType InstallationType { get; }
    string? VesselId { get; }
    bool IsCloud { get; }
    bool IsVessel { get; }
    bool CanAccess(string module, string action);
}
