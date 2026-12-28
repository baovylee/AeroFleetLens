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

    public async Task<HistoricalTrendViewModel>
        GetHistoricalTrendAsync(int days = 7)
    {
        if (days != 7 && days != 14 && days != 30)
        {
            throw new ArgumentException(
                "Days must be 7, 14 or 30.",
                nameof(days));
        }
        DateTime now = DateTime.UtcNow;
        DateTime endDate = now.Date;
        DateTime startDate = endDate.AddDays(-(days - 1));
        
        var histories = await _context.StatusHistories
            .AsNoTracking()
            .Where(h => h.ChangedAt <= now)
            .OrderBy(h => h.ChangedAt)
            .ThenBy(h => h.Id)
            .ToListAsync();

        var currentStatuses = new Dictionary<int, AircraftStatus>();

        var dailyStatuses = new List<DailyStatusViewModel>();

        int historyIndex = 0;

        for (DateTime date = startDate;
             date <= endDate;
             date = date.AddDays(1))
        {
            DateTime nextDay = date.AddDays(1);

            while (historyIndex < histories.Count &&
                   histories[historyIndex].ChangedAt < nextDay)
            {
                var history = histories[historyIndex];
                
                currentStatuses[history.AircraftId] = history.Status;
                
                historyIndex++;
            }
            
            int totalAircraft = currentStatuses.Count;

            int availableCount = currentStatuses.Values.Count(s => s == AircraftStatus.Available);

            int inFlightCount = currentStatuses.Values.Count(s => s == AircraftStatus.InFlight);
            
            int maintenanceCount = currentStatuses.Values
                .Count(s => s == AircraftStatus.Maintenance);

            int parkedCount = currentStatuses.Values.Count(s => s == AircraftStatus.Parked);
            
            dailyStatuses.Add(new DailyStatusViewModel
            {
                Date = date.ToString("yyyy-MM-dd"),
                TotalAircraft = totalAircraft,
                AvailableCount = availableCount,
                InFlightCount = inFlightCount,
                MaintenanceCount = maintenanceCount,
                ParkedCount = parkedCount,
                
                AvailabilityRate = totalAircraft == 0 
                    ? null : CalculatePercentage(
                    availableCount, 
                    totalAircraft),
                
                InFlightRate = totalAircraft == 0 
                    ? null 
                    : CalculatePercentage(
                        inFlightCount, 
                        totalAircraft),
                
                MaintenanceRate = totalAircraft == 0
                    ? null
                    : CalculatePercentage(
                        maintenanceCount,
                        totalAircraft),
                
                ParkedRate = totalAircraft == 0
                    ? null
                    : CalculatePercentage (
                        parkedCount,
                        totalAircraft),
            });
        }

        var validDays = dailyStatuses
            .Where(d => d.TotalAircraft > 0)
            .ToList();

        return new HistoricalTrendViewModel
        {
            Days = days,

            StartDate = startDate.ToString("yyyy-MM-dd"),

            EndDate = endDate.ToString("yyyy-MM-dd"),

            DaysWithData = validDays.Count,

            AverageAvailabilityRate = validDays.Count == 0
                ? null
                : Math.Round(validDays.Average(d => (double)d.AvailableCount / d.TotalAircraft * 100), 2),

            AverageMaintenanceRate = validDays.Count == 0
                ? null
                : Math.Round(validDays.Average(d => (double)d.MaintenanceCount / d.TotalAircraft * 100), 2),

            HighestAvailabilityRate = validDays.Count == 0
                ? null
                : validDays.Max(d => d.AvailabilityRate),

            LowestAvailabilityRate = validDays.Count == 0
                ? null
                : validDays.Min(d => d.AvailabilityRate),

            DailyStatuses = dailyStatuses
        };
    }
    
}