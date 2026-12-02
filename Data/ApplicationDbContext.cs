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
        
}