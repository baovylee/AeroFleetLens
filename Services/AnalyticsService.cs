namespace AeroFleetLens.Services;
using AeroFleetLens.Data;
using AeroFleetLens.Models;
using AeroFleetLens.ViewModels;
using Microsoft.EntityFrameworkCore;

public class AnalyticsService
{
    private readonly ApplicationDbContext _context;
    private readonly FleetStatusService _fleetStatusService;

    public AnalyticsService(ApplicationDbContext context, FleetStatusService fleetStatusService)
    {
        _context = context;
        _fleetStatusService = fleetStatusService;
    }

    public async Task<AnalyticsDashboardViewModel> GetDashboardAsync()
    {
        var aircrafts = await _context.Aircrafts.AsNoTracking().ToListAsync();

        var fleetStatus = await _fleetStatusService.GetFleetStatusAsync();

        int totalAircraft = aircrafts.Count;

        int currentYear = DateTime.UtcNow.Year;

        var aircraftAges = aircrafts.Select(a => currentYear - a.ManufacturingYear).ToList();

        return new AnalyticsDashboardViewModel()
        {
            TotalAircraft = totalAircraft,

            TotalManufacturers = aircrafts.Select(a => a.Manufacturer).Distinct().Count(),

            TotalModels = aircrafts.Select(a => a.Model).Distinct().Count(),

            AverageFleetAge = aircraftAges.Count == 0 ? 0 : Math.Round(aircraftAges.Average(), 1),

            OldestAircraftAge = aircraftAges.Count == 0 ? 0 : aircraftAges.Max(),
            
            YoungestAircraftAge = aircraftAges.Count == 0 ? 0 : aircraftAges.Min(),
            
            AvailableCount = fleetStatus.AvailableCount,
            
            InFlightCount = fleetStatus.InFlightCount,
            
            MaintenanceCount = fleetStatus.MaintenanceCount,
            
            ParkedCount = fleetStatus.ParkedCount,
            
            AvailabilityRate = CalculatePercentage(
                fleetStatus.AvailableCount,
                fleetStatus.TotalAircraft),
            
            MaintenanceRate = CalculatePercentage(
                fleetStatus.MaintenanceCount,
                fleetStatus.TotalAircraft),
            
            InFlightRate = CalculatePercentage(
                fleetStatus.InFlightCount,
                fleetStatus.TotalAircraft),
            
            ParkedRate = CalculatePercentage(
                fleetStatus.InFlightCount,
                fleetStatus.TotalAircraft),
            
            ManufacturerDistribution = 
                GetManufacturerDistribution(aircrafts),
            
            ModelDistribution = GetModelDistribution(aircrafts),
            
            AgeDistribution = GetAgeDistribution(aircraftAges),
            
            StatusDistribution = GetStatusDistribution(fleetStatus)
        };
    }

    private static double CalculatePercentage(int count, int total)
    {
        if (total == 0)
        {
            return 0;
        }

        return Math.Round((double)count / total * 100, 2);
    }

    private static List<ChartDataViewModel> 
        GetManufacturerDistribution(List<Aircraft> aircrafts)
    {
        int totalAircraft = aircrafts.Count;

        return aircrafts
            .GroupBy(a => a.Manufacturer)
            .Select(group => new ChartDataViewModel
            {
                Label = group.Key,
                Count = group.Count(),
                Percentage = CalculatePercentage(
                    group.Count(),
                    totalAircraft)
            }).OrderByDescending(item => item.Count).ThenBy(item => item.Label).ToList();
    }
    
    private static List<ChartDataViewModel> 
        GetModelDistribution(List<Aircraft> aircrafts)
    {
        int totalAircraft = aircrafts.Count;

        return aircrafts
            .GroupBy(a => a.Model)
            .Select(group => new ChartDataViewModel
            {
                Label = group.Key,
                Count = group.Count(),
                Percentage = CalculatePercentage(
                    group.Count(),
                    totalAircraft)
            }).OrderByDescending(item => item.Count).ThenBy(item => item.Label).ToList();
    }
    
    private static List<ChartDataViewModel> 
       GetAgeDistribution(List<int> aircraftAges)
    {
        int totalAircraft = aircraftAges.Count;

        var ageGroups = new[]
        {
            new
            {
                Label = "0-5 years",
                Min = 0,
                Max = 5
            },

            new
            {
                Label = "6-10 years",
                Min = 6,
                Max = 10
            },

            new
            {
                Label = "11-15 years",
                Min = 11,
                Max = 15
            },

            new
            {
                Label = "16-20 years",
                Min = 16,
                Max = 20
            },

            new
            {
                Label = "21+ years",
                Min = 21,
                Max = int.MaxValue
            },
        };

        return ageGroups.Select(group =>
        {
            int count = aircraftAges.Count(age =>
                age >= group.Min &&
                age <= group.Max);

            return new ChartDataViewModel
            {
                Label = group.Label,

                Count = count,

                Percentage = CalculatePercentage(count, totalAircraft)
            };
        }).ToList();
    }

    private static List<ChartDataViewModel>
        GetStatusDistribution(FleetStatusViewModel fleetStatus)
    {
        int totalAircraft = fleetStatus.TotalAircraft;

        return new List<ChartDataViewModel>
        {
            new()
            {
                Label = "Available",
                Count = fleetStatus.AvailableCount,
                Percentage = CalculatePercentage(
                    fleetStatus.AvailableCount,
                    totalAircraft)
            },
            new()
            {
                Label = "In Flight",
                Count = fleetStatus.InFlightCount,
                Percentage = CalculatePercentage(
                    fleetStatus.InFlightCount,
                    totalAircraft)
            },

            new()
            {
                Label = "Maintenance",
                Count = fleetStatus.MaintenanceCount,
                Percentage = CalculatePercentage(
                    fleetStatus.MaintenanceCount,
                    totalAircraft)
            },

            new()
            {
                Label = "Parked",
                Count = fleetStatus.ParkedCount,
                Percentage = CalculatePercentage(
                    fleetStatus.ParkedCount,
                    totalAircraft)
            },
        };
    }
}