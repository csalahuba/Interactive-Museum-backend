using Microsoft.EntityFrameworkCore;
using System.Text.Json;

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
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Museums>(entity =>
            {
                entity.Property(e => e.MuseumName)
                    .HasColumnType("jsonb")
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                        v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions)null));
            });
        }
    }
}