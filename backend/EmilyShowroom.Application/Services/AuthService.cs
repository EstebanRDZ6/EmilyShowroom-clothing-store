using EmilyShowroom.Application.Common;
using EmilyShowroom.Application.DTOs.Auth;
using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Application.Interfaces.Security;
using EmilyShowroom.Application.Interfaces.Services;
using EmilyShowroom.Domain.Entities;
using EmilyShowroom.Domain.Enums;

namespace EmilyShowroom.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, ITokenService tokenService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, string? ipAddress = null, CancellationToken cancellationToken = default)
    {
        var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);
        var user = users.FirstOrDefault(item => item.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid credentials.");
        }

        return await IssueTokensAsync(user, ipAddress, cancellationToken: cancellationToken);
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, string? ipAddress = null, CancellationToken cancellationToken = default)
    {
        var existingUsers = await _unitOfWork.Users.GetAllAsync(cancellationToken);
        if (existingUsers.Any(item => item.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new BadRequestException("Email already registered.");
        }

        var names = request.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var customer = new Customer
        {
            FirstName = names.FirstOrDefault() ?? request.FullName,
            LastName = names.Length > 1 ? string.Join(' ', names.Skip(1)) : string.Empty,
            Email = request.Email,
            Phone = "N/A",
            Status = CustomerStatus.Active
        };

        var user = new AppUser
        {
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = _passwordHasher.Hash(request.Password),
            Role = UserRole.Customer,
            CustomerId = customer.Id
        };

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.Customers.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await IssueTokensAsync(user, ipAddress, cancellationToken: cancellationToken);
    }

    public async Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto request, string? ipAddress = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            throw new BadRequestException("Refresh token is required.");
        }

        var tokenHash = _tokenService.ComputeRefreshTokenHash(request.RefreshToken);
        var refreshToken = await _unitOfWork.RefreshTokens.GetByTokenHashAsync(tokenHash, cancellationToken)
            ?? throw new UnauthorizedException("Refresh token is invalid.");

        if (refreshToken.RevokedAtUtc.HasValue || refreshToken.ExpiresAtUtc <= DateTime.UtcNow)
        {
            throw new UnauthorizedException("Refresh token is expired or revoked.");
        }

        var user = await _unitOfWork.Users.GetByIdAsync(refreshToken.AppUserId, cancellationToken)
            ?? throw new UnauthorizedException("User not found.");

        return await IssueTokensAsync(user, ipAddress, refreshToken, cancellationToken);
    }

    public async Task RevokeRefreshTokenAsync(Guid authenticatedUserId, RevokeRefreshTokenRequestDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            throw new BadRequestException("Refresh token is required.");
        }

        var tokenHash = _tokenService.ComputeRefreshTokenHash(request.RefreshToken);
        var refreshToken = await _unitOfWork.RefreshTokens.GetByTokenHashAsync(tokenHash, cancellationToken)
            ?? throw new NotFoundException("Refresh token not found.");

        if (refreshToken.AppUserId != authenticatedUserId)
        {
            throw new UnauthorizedException("You are not allowed to revoke this refresh token.");
        }

        if (!refreshToken.RevokedAtUtc.HasValue)
        {
            refreshToken.RevokedAtUtc = DateTime.UtcNow;
            refreshToken.RevokedReason = "Manual revoke";
            _unitOfWork.RefreshTokens.Update(refreshToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<AuthResponseDto> IssueTokensAsync(AppUser user, string? ipAddress = null, RefreshToken? rotatingToken = null, CancellationToken cancellationToken = default)
    {
        var generatedRefreshToken = _tokenService.GenerateRefreshToken();

        if (rotatingToken is not null)
        {
            rotatingToken.RevokedAtUtc = DateTime.UtcNow;
            rotatingToken.ReplacedByTokenHash = generatedRefreshToken.TokenHash;
            rotatingToken.RevokedReason = "Rotated";
            _unitOfWork.RefreshTokens.Update(rotatingToken);
        }

        await _unitOfWork.RefreshTokens.AddAsync(new RefreshToken
        {
            AppUserId = user.Id,
            TokenHash = generatedRefreshToken.TokenHash,
            ExpiresAtUtc = generatedRefreshToken.ExpiresAtUtc,
            CreatedByIp = string.IsNullOrWhiteSpace(ipAddress) ? "unknown" : ipAddress
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            UserId = user.Id,
            CustomerId = user.CustomerId,
            Token = _tokenService.GenerateToken(user),
            RefreshToken = generatedRefreshToken.Token,
            ExpiresAtUtc = _tokenService.GetExpirationUtc(),
            RefreshTokenExpiresAtUtc = generatedRefreshToken.ExpiresAtUtc,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }
}
