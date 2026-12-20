using Microsoft.EntityFrameworkCore;
using ZaventemWindMeter.api.Models;

namespace ZaventemWindMeter.api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<WindReading> WindReadings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // index instellen voor zoeken op datum

            modelBuilder.Entity<WindReading>()
                .HasIndex(w => w.RecordedAt)
                .IsUnique(); // voorkom dubbele metingen
        }
    }
}
