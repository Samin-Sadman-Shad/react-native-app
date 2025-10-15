using Microsoft.EntityFrameworkCore;
using FarmTankMonitoring.Api.Models;

namespace FarmTankMonitoring.Api.Data
{
    public class FarmTankDbContext : DbContext
    {
        public FarmTankDbContext(DbContextOptions<FarmTankDbContext> options) : base(options)
        {
        }
        
        public DbSet<Tank> Tanks { get; set; }
        public DbSet<SensorReading> SensorReadings { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Tank configuration
            modelBuilder.Entity<Tank>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Name).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Capacity).HasPrecision(10, 2);
                entity.Property(t => t.CurrentLevel).HasPrecision(10, 2);
                entity.Property(t => t.CriticalLevel).HasPrecision(10, 2);
                entity.Property(t => t.WarningLevel).HasPrecision(10, 2);
                entity.Property(t => t.LastUpdated);
                entity.Property(t => t.IsActive);
                
                // Ignore calculated properties
                entity.Ignore(t => t.FillPercentage);
                entity.Ignore(t => t.Status);
                
                // Index for performance
                entity.HasIndex(t => t.IsActive);
                entity.HasIndex(t => t.LastUpdated);
            });
            
            // SensorReading configuration
            modelBuilder.Entity<SensorReading>(entity =>
            {
                entity.HasKey(sr => sr.Id);
                entity.Property(sr => sr.Level).HasPrecision(10, 2);
                entity.Property(sr => sr.Timestamp);
                entity.Property(sr => sr.Notes).HasMaxLength(500);
                
                // Foreign key relationship
                entity.HasOne(sr => sr.Tank)
                      .WithMany(t => t.SensorReadings)
                      .HasForeignKey(sr => sr.TankId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                // Index for performance
                entity.HasIndex(sr => sr.TankId);
                entity.HasIndex(sr => sr.Timestamp);
            });
        }
    }
}