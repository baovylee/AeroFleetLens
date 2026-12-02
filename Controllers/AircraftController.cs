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

    public async Task<IActionResult> Index()
    {
        var aircraftList = await _context.Aircrafts.ToListAsync();
        return View(aircraftList);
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