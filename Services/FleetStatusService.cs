namespace AeroFleetLens.Services;
using AeroFleetLens.Data;
using AeroFleetLens.Models;
using AeroFleetLens.ViewModels;
using Microsoft.EntityFrameworkCore;

public class FleetStatusService
{
    private readonly ApplicationDbContext _context;

    public FleetStatusService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task InitializeStatusesAsync()
    {
        var aircraftIds = await _context.Aircrafts
            .Where (a => !a.StatusHistories.Any())
            .Select (a => a.Id)
            .ToListAsync ();

        if (aircraftIds.Count == 0)
        {
            return;
        }
        
        var initialStatuses = aircraftIds.Select(id => new StatusHistory
        {
            AircraftId = id,
            Status = AircraftStatus.Available,
            ChangedAt = DateTime.UtcNow,
            Notes = "Initial simulated aircraft status."
        }). ToList();
        
        await _context.StatusHistories.AddRangeAsync(initialStatuses);
        
        await _context.SaveChangesAsync();
        
        Console.WriteLine($"Initialized statuses for {initialStatuses.Count} aircraft.");
    }
    
    public async Task<FleetStatusViewModel> GetFleetStatusAsync()
    {
        var aircrafts = await _context.Aircrafts
            .AsNoTracking()
            .OrderBy(a => a.Registration)
            .Select(a => new AircraftStatusItemViewModel
            {
                AircraftId = a.Id,
                Registration = a.Registration,
                Model = a.Model,
                Manufacturer = a.Manufacturer,

                CurrentStatus = a.StatusHistories
                    .OrderByDescending(s => s.ChangedAt)
                    .ThenByDescending(s => s.Id)
                    .Select(s => (AircraftStatus?)s.Status)
                    .FirstOrDefault() ?? AircraftStatus.Available,

                LastUpdated = a.StatusHistories
                    .OrderByDescending(s => s.ChangedAt)
                    .ThenByDescending(s => s.Id)
                    .Select(s => (DateTime?)s.ChangedAt)
                    .FirstOrDefault(),

                Notes = a.StatusHistories
                    .OrderByDescending(s => s.ChangedAt)
                    .ThenByDescending(s => s.Id)
                    .Select(s => s.Notes)
                    .FirstOrDefault() ?? string.Empty
            }).ToListAsync();

        return new FleetStatusViewModel
        {
            TotalAircraft = aircrafts.Count,

            AvailableCount = aircrafts.Count(a => a.CurrentStatus == AircraftStatus.Available),
            InFlightCount = aircrafts.Count(a => a.CurrentStatus == AircraftStatus.InFlight),
            MaintenanceCount = aircrafts.Count(a => a.CurrentStatus == AircraftStatus.Maintenance),
            ParkedCount = aircrafts.Count(a => a.CurrentStatus == AircraftStatus.Parked),

            Aircrafts = aircrafts
        };
    }

    public async Task<UpdateStatusViewModel?> GetUpdateModelAsync(int aircraftId)
    {
        var aircraft = await _context.Aircrafts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == aircraftId);

        if (aircraft == null)
        {
            return null;
        }

        var currentStatus = await GetCurrentStatusAsync(aircraftId);
        return new UpdateStatusViewModel
        {
            AircraftId = aircraft.Id,
            CurrentStatus = currentStatus,
            Registration = aircraft.Registration,
            Model = aircraft.Model,
            NewStatus = currentStatus,
        };
    }

    public async Task<AircraftStatus> GetCurrentStatusAsync(int aircraftId)
    {
        var status = await _context.StatusHistories
            .AsNoTracking()
            .Where(s => s.AircraftId == aircraftId)
            .OrderByDescending(s => s.ChangedAt)
            .ThenByDescending(s => s.Id)
            .Select(s => (AircraftStatus?)s.Status)
            .FirstOrDefaultAsync();
        
        return status ?? AircraftStatus.Available;
    }

    public async Task<(bool Success, string Message)> UpdateStatusAsync(
        int aircraftId,
        AircraftStatus newStatus,
        string? notes)
    {
        bool aircraftExists = await _context.Aircrafts.AnyAsync(a => a.Id == aircraftId);
        if (!aircraftExists)
        {
            return (false, "Aircraft not found");
        }

        if (!Enum.IsDefined(typeof(AircraftStatus), newStatus))
        {
            return (false, "Invalid aircraft status.");
        }

        notes = notes?.Trim() ?? string.Empty;

        if (notes.Length > 500)
        {
            return (false, "Notes cannot exceed 500 characters.");
        }
        
        var currentStatus = await GetCurrentStatusAsync(aircraftId);

        if (currentStatus == newStatus)
        {
            return (false, "Aircraft already has the selected status.");
        }

        var statusHistory = new StatusHistory
        {
            AircraftId = aircraftId,
            Status = newStatus,
            ChangedAt = DateTime.UtcNow,
            Notes = notes
        };

        _context.StatusHistories.Add(statusHistory);
        await _context.SaveChangesAsync();
        return (true, "Aircraft status updated successfully.");
    }

    public async Task<AircraftHistoryViewModel?> GetHistoryAsync(int aircraftId)
    {
        var aircraft = await _context.Aircrafts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == aircraftId);

        if (aircraft == null) {
            return null;
        }

        var histories = await _context.StatusHistories
            .AsNoTracking()
            .Where(s => s.AircraftId == aircraft.Id)
            .OrderByDescending(s => s.ChangedAt)
            .ThenByDescending(s => s.Id)
            .ToListAsync();

        return new AircraftHistoryViewModel
        {
            AircraftId = aircraft.Id,
            Registration = aircraft.Registration,
            Model = aircraft.Model,

            CurrentStatus = histories.FirstOrDefault()?.Status ?? AircraftStatus.Available,

            Histories = histories
        };
    }
}