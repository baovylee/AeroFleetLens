namespace AeroFleetLens.Data;
using Microsoft.EntityFrameworkCore;

public static class DbInitializer
{
    // Aircraft come from Datasets/aircraft.csv (see scripts/UpdateFleet.cs)
    public static void Initialize(ApplicationDbContext context)
    {
        context.Database.Migrate();
    }
}
