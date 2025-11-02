using RefreshTokenAPI.DTOs;
using System.Security.Claims;

namespace RefreshTokenAPI.Ropsitory
{
    public interface IJWTManagerRepository
    {
        Tokens GenerateToken(string userName);
        Tokens GenerateRefreshToken(string userName);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
