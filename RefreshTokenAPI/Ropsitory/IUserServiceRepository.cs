using RefreshTokenAPI.DTOs;
using RefreshTokenAPI.Models;

namespace RefreshTokenAPI.Ropsitory
{
    public interface IUserServiceRepository
    {
        Task<bool> IsValidUserAsync(UserLogin users);

        UserRefreshTokens AddUserRefreshTokens(UserRefreshTokens user);

        UserRefreshTokens GetSavedRefreshTokens(string username, string refreshtoken);

        void DeleteUserRefreshTokens(string username, string refreshToken);
    }
}
