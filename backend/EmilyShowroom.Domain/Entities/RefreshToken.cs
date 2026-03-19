using EmilyShowroom.Domain.Common;

namespace EmilyShowroom.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid AppUserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string CreatedByIp { get; set; } = string.Empty;
    public string? ReplacedByTokenHash { get; set; }
    public string? RevokedReason { get; set; }
    public AppUser? AppUser { get; set; }
}