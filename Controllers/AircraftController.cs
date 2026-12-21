using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using AeroFleetLens.Data;

namespace AeroFleetLens.Controllers;

public class AircraftController : Controller
{
    private readonly ApplicationDbContext _context;

    // create constructor
    public AircraftController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? search,
        string? manufacturer,
        string? sortBy)
    {
        // Normalize user input
        search = search?.Trim();
        
        // Trim manufacturer
        manufacturer = manufacturer?.Trim();
        
        // create an IQueryable using AsQueryable()
        var query = _context.Aircrafts.AsQueryable();
        
        // check if search is not null or whitespace
        if (!string.IsNullOrWhiteSpace(search))
        {
            string keyword = search.ToLowerInvariant();
            
            query = query.Where(a =>
                a.Registration.ToLower().Contains(keyword) ||
                a.Model.ToLower().Contains(keyword));
        }
        
        // check if manufacturer is not null or white space
        if (!string.IsNullOrWhiteSpace(manufacturer))
        {
            query = query.Where(a => a.Manufacturer == manufacturer);
        }
        
        // Validate sorting parameter
        if (sortBy is not (
            "registration_asc" or
            "registration_desc" or
            "newest" or
            "oldest"))
        {
            // Assign default sorting values
            sortBy = "registration_asc";
        }
        
        // Apply sorting
        query = sortBy switch
        {
            // Registration descending
            "registration_desc" => query.OrderByDescending(a => a.Registration),
            // Newest aircraft first
            "newest" => query.OrderByDescending(a => a.ManufacturingYear).ThenBy(a => a.Registration),
            // Oldest aircraft first
            "oldest" => query.OrderBy(a => a.ManufacturingYear).ThenBy(a => a.Registration),
            // Default registration ascending
            _ => query.OrderBy(a => a.Registration)
        };
        
        // Retrieve all unique manufacturers from the database using Select(), Distinct(), OrderBy() and ToListAsync()
        var manufacturers = await _context.Aircrafts
            .Select(a => a.Manufacturer)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync();
        
        // NEW: Count all aircraft in the database
        var totalAircraft = await _context.Aircrafts.CountAsync();
        var aircraftList = await query.AsNoTracking().ToListAsync();
        
        // Pass manufacturers using ViewBag
        ViewBag.Manufacturers = manufacturers;
        ViewBag.CurrentSearch = search;
        ViewBag.CurrentManufacturer = manufacturer;
        ViewBag.CurrentSort = sortBy;
        // Pass total aircraft count to the View
        ViewBag.TotalAircraft = totalAircraft;
        ViewBag.TotalManufacturers= manufacturers.Count;
        
        // pass aircraft list to the View
        return View(aircraftList);
    }

    public async Task<IActionResult> Details(int id)
    {
        // find aircraft by id using FindAsync()
        var aircraft = await _context.Aircrafts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        
        // check if aircraft is null
        if (aircraft == null)
        {
            // return NotFound() if aircraft does not exist
            return NotFound();
        }
        
        // pass aircraft to the View
        return View(aircraft);
    }
}