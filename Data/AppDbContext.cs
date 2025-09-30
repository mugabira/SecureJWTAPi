using Microsoft.EntityFrameworkCore;
using SecureJWTAPi.Models;

namespace SecureJWTAPi.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //seed some data.
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1, Username = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("adminpass"),
                    Role = "Admin"

                },
                new User
                {
                    Id = 2, Username = "user", PasswordHash = BCrypt.Net.BCrypt.HashPassword("userpass"), Role = "User"
                }
            );
        }
    }
}
