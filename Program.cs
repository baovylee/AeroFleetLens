using System.Globalization;
using Microsoft.EntityFrameworkCore;
using AeroFleetLens.Data;
using AeroFleetLens.Models;
using AeroFleetLens.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<AircraftImportService>();

builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

string filePath = Path.Combine(
    app.Environment.ContentRootPath,
    "Datasets",
    "aircraft.csv"
);

if (File.Exists(filePath))
{
    // read all lines from the CSV file
    string[] lines = File.ReadAllLines(filePath);
    // create a List<Aircraft>
    List<Aircraft> aircraftList = new List<Aircraft>();
    // loop through the lines and skip the header
    foreach (string line in lines.Skip(1))
    {
        Console.WriteLine(line);

        // inside the loop: split each line into columns
        string[] columns = line.Split(',');
        // create an Aircraft object
        Aircraft aircraft = new Aircraft
        {
            Registration = columns[0],
            Model = columns[1],
            Manufacturer = columns[2],
            // convert ManufacturingYear to int
            ManufacturingYear = int.Parse(columns[3]),
            SerialNumber = columns[4],
            // convert DeliveryDate to DateTime
            DeliveryDate = DateTime.ParseExact(
                columns[5],
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture
            ),
            ImageUrl =  columns[6],
        };

        // Add aircraft to the list
        aircraftList.Add(aircraft);
    }
    // outside the loop: print the total number of parsed aircraft
    Console.WriteLine($"Total parsed aircraft: {aircraftList.Count}");
    
    // print registration, model and year for every aircraft in the list
    foreach (Aircraft aircraft in aircraftList)
    {
        Console.WriteLine(
            $"{aircraft.Registration}- {aircraft.Model} - {aircraft.ManufacturingYear}");
    }
}
else
{
    Console.WriteLine("CSV file not found.");
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    DbInitializer.Initialize(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
