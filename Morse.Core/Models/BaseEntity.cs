using Morse.Core.Enums;

namespace Morse.Core.Models;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false;
    public SyncStatus SyncStatus { get; set; } = SyncStatus.Synced;
    public DateTime? SyncedAt { get; set; }
    public string? SyncedBy { get; set; }
}
