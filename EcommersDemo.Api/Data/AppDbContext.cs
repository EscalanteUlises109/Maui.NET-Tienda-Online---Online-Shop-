using DemoEcommerce.Library.Models;
using Microsoft.EntityFrameworkCore;
namespace EcommersDemo.Api.Data
    
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options ) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> categories { get; set; }
    }
}
