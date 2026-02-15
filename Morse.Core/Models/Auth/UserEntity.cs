namespace Morse.Core.Models.Auth;

public class UserEntity : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "user";
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? VesselId { get; set; }
}
