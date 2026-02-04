using Microsoft.EntityFrameworkCore;
using Museum.Models;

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

        public DbSet<Questions> Questions { get; set; }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Artifacts>().OwnsMany(a => a.ArtifactName);
            modelBuilder.Entity<Artifacts>().OwnsMany(a => a.ArtifactDescription);
            modelBuilder.Entity<Museums>().OwnsMany(m => m.MuseumName);
            modelBuilder.Entity<Museums>().OwnsMany(m => m.MuseumDescription);
            modelBuilder.Entity<Questions>().OwnsMany(q => q.Question);
            modelBuilder.Entity<Questions>().OwnsMany(q => q.Labels);
        }
    }
}