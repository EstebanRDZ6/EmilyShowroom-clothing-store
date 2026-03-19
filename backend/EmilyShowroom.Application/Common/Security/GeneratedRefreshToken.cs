namespace EmilyShowroom.Application.Common.Security;

public sealed class GeneratedRefreshToken
{
    public string Token { get; init; } = string.Empty;
    public string TokenHash { get; init; } = string.Empty;
    public DateTime ExpiresAtUtc { get; init; }
}