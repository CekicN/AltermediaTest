using AltermediaZadatak.Models;
using Microsoft.EntityFrameworkCore;

namespace AltermediaZadatak
{
    public class AltermediaDbContext : DbContext
    {
        public AltermediaDbContext(DbContextOptions<AltermediaDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Newspaper> Newspapers { get; set; }
        public DbSet<NewspaperLock> NewspaperLocks{ get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(typeof(AltermediaDbContext).Assembly);
            base.OnModelCreating(builder);
        }
    }
}
