using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user);
    DateTime GetAccessTokenExpiration();
    string GenerateRefreshToken();
    DateTime GetRefreshTokenExpiration();
}
