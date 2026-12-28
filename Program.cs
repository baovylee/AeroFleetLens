using Microsoft.EntityFrameworkCore;
using AeroFleetLens.Data;
using AeroFleetLens.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<AircraftImportService>();

builder.Services.AddScoped<FleetStatusService>();

builder.Services.AddScoped<AnalyticsService>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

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

    if (File.Exists(filePath))
    {
        int importedCount = await importService.ImportAsync(filePath);

        Console.WriteLine(
            $"Import completed. {importedCount} aircraft added."
        );
    }
    else
    {
        Console.WriteLine("Aircraft CSV file not found.");
    }

    var fleetStatusService = scope.ServiceProvider
        .GetRequiredService<FleetStatusService>();

    await fleetStatusService.InitializeStatusesAsync();
}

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
    pattern: "{controller=Aircraft}/{action=Index}/{id?}"
);

app.Run();