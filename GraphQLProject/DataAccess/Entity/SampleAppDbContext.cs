using Microsoft.EntityFrameworkCore;

namespace GraphQLProject.DataAccess.Entity
{
    public class SampleAppDbContext : DbContext
    {
        public SampleAppDbContext(DbContextOptions options) : base(options)
        {
            Database.EnsureCreated();
        }
        public DbSet<Product> Product { get; set; }
        public DbSet<Movement> Movement { get; set; }
    }
}
