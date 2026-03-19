namespace EmilyShowroom.Application.DTOs.Auth;

public class RevokeRefreshTokenRequestDto
{
    public string RefreshToken { get; set; } = string.Empty;
}