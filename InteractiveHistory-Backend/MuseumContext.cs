using Microsoft.EntityFrameworkCore;

namespace Museum
{
    public class MuseumContext : DbContext
    {
        public MuseumContext(DbContextOptions<MuseumContext> options) : base(options)
        {
        }

        public DbSet<Artifacts> Artifacts { get; set; }

        public DbSet<Beacons> Beacons { get; set; }
        
        public DbSet<Museums> Museums { get; set; }
    }
}