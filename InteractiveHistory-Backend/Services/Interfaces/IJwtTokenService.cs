using System.Security.Claims;

namespace Museum.Services.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(int userId, string username, string role);
        string GenerateRefreshToken(int userId);
        ClaimsPrincipal? ValidateToken(string token);
    }
}
