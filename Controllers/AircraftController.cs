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
        // create an IEqueryable using AsQueryable()
        var query = _context.Aircrafts.AsQueryable();
        // check if search is not null or whitespace
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(a =>
                a.Registration.Contains(search) ||
                a.Model.Contains(search));
        }
        
        // check if manufacturer is not null or white space
        if (!string.IsNullOrWhiteSpace(manufacturer))
        {
            query = query.Where(a => a.Manufacturer == manufacturer);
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
        
        // Pass manufacturers using ViewBag
        ViewBag.Manufacturers = manufacturers;
        ViewBag.CurrentSearch = search;
        ViewBag.CurrentManufacturer = manufacturer;
        ViewBag.CurrentSort = sortBy ?? "registration_asc";
        
        // execute the query using ToListAsync()
        var queryResult = await query.AsNoTracking().ToListAsync();
        
        // pass aircraft list to the View
        return View(queryResult);
    }

    public async Task<IActionResult> Details(int id)
    {
        // find aircraft by id using FindAsync()
        var aircraft = await _context.Aircrafts.FindAsync(id);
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