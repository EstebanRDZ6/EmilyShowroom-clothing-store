using EmilyShowroom.Application.DTOs.Auth;

namespace EmilyShowroom.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto request, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task RevokeRefreshTokenAsync(Guid authenticatedUserId, RevokeRefreshTokenRequestDto request, CancellationToken cancellationToken = default);
}
