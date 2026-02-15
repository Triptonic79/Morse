namespace Morse.Core.Enums;

public enum InstallationType
{
    Cloud,
    Vessel
}

public enum TenantLevel
{
    PAS,
    Company,
    Vessel
}

public enum SyncStatus
{
    Pending,
    Synced,
    Conflict,
    Failed
}
