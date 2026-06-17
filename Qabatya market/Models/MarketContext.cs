using Microsoft.EntityFrameworkCore;

namespace Qabatya_market.Models
{
    public class MarketContext : DbContext
    {
        public MarketContext(DbContextOptions<MarketContext> options)
            : base(options)
        { }

        public DbSet<Product> Products { get; set; }

        public DbSet<Category>Categories { get; set; }

        public DbSet<User> Users { get; set; }


    }
}
