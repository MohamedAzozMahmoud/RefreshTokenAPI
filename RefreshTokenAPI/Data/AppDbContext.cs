using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RefreshTokenAPI.Models;

namespace RefreshTokenAPI.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }

        public DbSet<UserRefreshTokens> UserRefreshToken { get; set; }
        public DbSet<UserRegister> UserRegisters { get; set; }
    }
}
