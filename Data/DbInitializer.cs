namespace AeroFleetLens.Data;
using AeroFleetLens.Models;
using Microsoft.EntityFrameworkCore;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        context.Database.Migrate();
        // check if the Aircraft table contains data
        if (context.Aircrafts.Any())
        {
            return;
        }
        
        // create aircraft1
        Aircraft aircraft1 = new Aircraft
        {
            Registration = "DEMO-001",
            Model = "CRJ-900",
            Manufacturer = "Bombardier",
            ManufacturingYear = 2014,
            SerialNumber = "SN-001",
            DeliveryDate = new DateTime(2015, 3, 20),
            ImageUrl = "/images/crj900.jpg"
        };
        
        
        // create aircraft2
        Aircraft aircraft2 = new Aircraft
        {
            Registration = "DEMO-002",
            Model = "Dash 8-400",
            Manufacturer = "De Havilland Canada",
            ManufacturingYear = 2013,
            SerialNumber = "SN-002",
            DeliveryDate = new DateTime(2015, 4, 16),
            ImageUrl = "/images/q400.jpg"
        };
        
        // Add aircraft entities
        context.Aircrafts.AddRange(aircraft1, aircraft2);
        
        // Save changes to the database
        context.SaveChanges();
    }
}