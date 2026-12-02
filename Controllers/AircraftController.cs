using Microsoft.AspNetCore.Mvc;
using AeroFleetLens.Models;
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
}