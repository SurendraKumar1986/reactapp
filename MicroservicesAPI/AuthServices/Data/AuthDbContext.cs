using Microsoft.EntityFrameworkCore;

namespace AuthServices.Data
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
                
        }
        public DbSet<Users> Users { get; set; } = null!;
    }
}
