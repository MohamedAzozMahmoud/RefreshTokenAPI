using Microsoft.AspNetCore.Identity;
using RefreshTokenAPI.Data;
using RefreshTokenAPI.DTOs;
using RefreshTokenAPI.Models;

namespace RefreshTokenAPI.Ropsitory
{
    public class UserServiceRepository : IUserServiceRepository
    {
        private readonly AppDbContext _db;

        public UserServiceRepository(UserManager<IdentityUser> userManager, AppDbContext db)
        {
            this._db = db;
        }

        public UserRefreshTokens AddUserRefreshTokens(UserRefreshTokens user)
        {
            _db.UserRefreshToken.Add(user);
            _db.SaveChanges();
            return user;
        }

        public void DeleteUserRefreshTokens(string username, string refreshToken)
        {
            var item = _db.UserRefreshToken.FirstOrDefault(x => x.UserName == username && x.RefreshToken == refreshToken);
            if (item != null)
            {
                _db.UserRefreshToken.Remove(item);
            }
        }

        public UserRefreshTokens GetSavedRefreshTokens(string username, string refreshToken)
        {
            return _db.UserRefreshToken.FirstOrDefault(x => x.UserName == username && x.RefreshToken == refreshToken && x.IsActive == true);
        }

        public async Task<bool> IsValidUserAsync(UserLogin users)
        {
            var u = _db.UserRegisters.FirstOrDefault(o => o.Email == users.Email && o.Password == users.Password);

            if (u != null)
                return true;
            else
                return false;
        }
    }
}