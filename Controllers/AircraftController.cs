using Microsoft.AspNetCore.Mvc;
using AeroFleetLens.Models;

namespace AeroFleetLens.Controllers;

public class AircraftController : Controller
{
    public IActionResult Index()
    {
        
        // create a List<Aircraft>
        List<Aircraft> aircraftList = new List<Aircraft>();
        
        // create aircraft1
        Aircraft aircraft1 = new Aircraft
        {
            Id = 1,
            Registration = "DEMO-001",
            Model = "CRJ-900",
            Manufacturer = "Bombardier",
            ManufacturingYear = 2014,
            SerialNumber = "SN-001",
            DeliveryDate = new DateTime(2015, 3, 20),
            ImageUrl = "/images/crj900.jpg"
        };
        
        
        // create aircraft2
        Aircraft aircraft2 = new Aircraft
        {
            Id = 2,
            Registration = "DEMO-002",
            Model = "Dash 8-400",
            Manufacturer = "De Havilland Canada",
            ManufacturingYear = 2013,
            SerialNumber = "SN-002",
            DeliveryDate = new DateTime(2015, 4, 16),
            ImageUrl = "/images/q400.jpg"
        };
        
        // add aircraft1 and aircraft2 to the list
        aircraftList.Add(aircraft1);
        aircraftList.Add(aircraft2);
        
        // return the list to the view
        return View(aircraftList);
    }
}