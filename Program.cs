using Microsoft.EntityFrameworkCore;
using AeroFleetLens.Data;
using AeroFleetLens.Services;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<AircraftImportService>();

// Register database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// Initialize database and test CSV import
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    DbInitializer.Initialize(context);

    var importService = scope.ServiceProvider
        .GetRequiredService<AircraftImportService>();

    string filePath = Path.Combine(
        app.Environment.ContentRootPath,
        "Datasets",
        "aircraft.csv"
    );

    var aircraftList = importService.ReadCsv(filePath);

    Console.WriteLine($"Total parsed aircraft: {aircraftList.Count}");

    foreach (var aircraft in aircraftList)
    {
        Console.WriteLine(
            $"{aircraft.Registration} - " +
            $"{aircraft.Model} - " +
            $"{aircraft.ManufacturingYear}"
        );
    }
}

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();