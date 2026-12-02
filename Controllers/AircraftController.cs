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

    public async Task<IActionResult> Index(string? search)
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