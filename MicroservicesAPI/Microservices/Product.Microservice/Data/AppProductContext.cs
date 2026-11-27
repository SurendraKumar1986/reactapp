using Microsoft.EntityFrameworkCore;

namespace Products.Microservice.Data
{
    public class AppProductContext: DbContext
    {
        public AppProductContext(DbContextOptions<AppProductContext> options):base(options)
        {
            
        }

        public DbSet<Entities.Category> Categories { get; set; }
        public DbSet<Entities.Brand> Brands { get; set; }
        public DbSet<Entities.Product> Products { get; set; }
        public DbSet<Entities.ProductImage> ProductImages { get; set; }
        public DbSet<Entities.ProductVariant> ProductVariants { get; set; }
    }
}
