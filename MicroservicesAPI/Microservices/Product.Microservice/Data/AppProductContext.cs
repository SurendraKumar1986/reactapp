using Microsoft.EntityFrameworkCore;

namespace Product.Microservice.Data
{
    public class AppProductContext: DbContext
    {
        public AppProductContext(DbContextOptions<AppProductContext> options):base(options)
        {
            
        }
        public DbSet<Entities.GroceryProduct> GroceryProducts { get; set; }
        public DbSet<Entities.GroceryCategory> GroceryCategories { get; set; }
    }
}
