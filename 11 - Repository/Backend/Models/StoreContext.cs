using Microsoft.EntityFrameworkCore;

namespace Backend.Models
{
    public class StoreContext : DbContext
    {

        // "base" is equals to "this" or "super"
        // The context will be received and passed to the parent class
        public StoreContext(DbContextOptions<StoreContext> options) : base(options) { }

        // The context represents the core. It represents what entities the database will have.
        public DbSet<Beer> Beers { get; set; }
        public DbSet<Brand> Brands { get; set; }

        /*
         * How to inject the context for our controllers to use. Check the "ConnectionString" 
         * variable in the "appsettings.json"  and Program.cs files
         */
    }
}
