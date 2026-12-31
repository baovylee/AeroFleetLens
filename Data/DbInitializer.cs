namespace AeroFleetLens.Data;
using Microsoft.EntityFrameworkCore;

public static class DbInitializer
{
    // Aircraft come from Datasets/aircraft.csv (see scripts/update_fleet.py)
    public static void Initialize(ApplicationDbContext context)
    {
        context.Database.Migrate();
    }
}
