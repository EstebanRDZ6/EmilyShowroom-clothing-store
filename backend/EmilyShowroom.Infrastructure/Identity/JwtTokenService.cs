using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using EmilyShowroom.Application.Common.Security;
using EmilyShowroom.Application.Interfaces.Security;
using EmilyShowroom.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace EmilyShowroom.Infrastructure.Identity;

public class JwtTokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(AppUser user)
    {
        var jwtSection = _configuration.GetSection("JwtSettings");
        var key = jwtSection["Key"] ?? throw new InvalidOperationException("JWT key is not configured.");
        var issuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("JWT issuer is not configured.");
        var audience = jwtSection["Audience"] ?? throw new InvalidOperationException("JWT audience is not configured.");

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        if (user.CustomerId.HasValue)
        {
            claims.Add(new Claim("customer_id", user.CustomerId.Value.ToString()));
        }

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: GetExpirationUtc(),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public DateTime GetExpirationUtc()
    {
        var lifetimeMinutes = int.TryParse(_configuration["JwtSettings:LifetimeMinutes"], out var minutes) ? minutes : 120;
        return DateTime.UtcNow.AddMinutes(lifetimeMinutes);
    }

    public GeneratedRefreshToken GenerateRefreshToken()
    {
        var tokenBytes = RandomNumberGenerator.GetBytes(64);
        var refreshToken = Convert.ToBase64String(tokenBytes);
        var lifetimeDays = int.TryParse(_configuration["JwtSettings:RefreshTokenLifetimeDays"], out var days) ? days : 14;

        return new GeneratedRefreshToken
        {
            Token = refreshToken,
            TokenHash = ComputeRefreshTokenHash(refreshToken),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(lifetimeDays)
        };
    }

    public string ComputeRefreshTokenHash(string token)
    {
        var tokenBytes = Encoding.UTF8.GetBytes(token);
        var hashBytes = SHA256.HashData(tokenBytes);
        return Convert.ToHexString(hashBytes);
    }
}
