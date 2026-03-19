using EmilyShowroom.Application.Common.Security;
using EmilyShowroom.Domain.Entities;

namespace EmilyShowroom.Application.Interfaces.Security;

public interface ITokenService
{
    string GenerateToken(AppUser user);
    DateTime GetExpirationUtc();
    GeneratedRefreshToken GenerateRefreshToken();
    string ComputeRefreshTokenHash(string token);
}
