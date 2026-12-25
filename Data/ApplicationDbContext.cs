namespace AeroFleetLens.Data;
using Microsoft.EntityFrameworkCore;
using AeroFleetLens.Models;

public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }
        
        public DbSet<Aircraft> Aircrafts { get; set; }
        
        public DbSet<StatusHistory> StatusHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<StatusHistory>()
                .HasOne(s => s.Aircraft)
                .WithMany(a => a.StatusHistories)
                .HasForeignKey(s => s.AircraftId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<StatusHistory>()
                .Property(s => s.Status)
                .HasConversion<string>()
                .IsRequired();
            
            modelBuilder.Entity<StatusHistory>()
                .Property(s => s.Notes)
                .HasMaxLength(500);

            modelBuilder.Entity<StatusHistory>()
                .HasIndex(s => new
                {
                    s.AircraftId,
                    s.ChangedAt
                });
        }
}