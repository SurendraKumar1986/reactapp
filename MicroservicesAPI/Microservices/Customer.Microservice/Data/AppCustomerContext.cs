using Microsoft.EntityFrameworkCore;

namespace Customer.Microservice.Data
{
    public class AppCustomerContext : DbContext
    {
        public AppCustomerContext(DbContextOptions<AppCustomerContext> options) : base(options)
        {

        }
        public DbSet<Entities.CustomerModel> Customers { get; set; }
    }
}
