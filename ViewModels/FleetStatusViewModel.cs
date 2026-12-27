using AeroFleetLens.Models;
namespace AeroFleetLens.ViewModels;

public class FleetStatusViewModel
{
    public int TotalAircraft {get; set;}
    public int AvailableCount {get; set;}
    public int InFlightCount {get; set;}
    public int MaintenanceCount {get; set;}
    public int ParkedCount {get; set;}

    public List<AircraftStatusItemViewModel> Aircrafts { get; set; }
        = new();
    
}

public class AircraftStatusItemViewModel
{
    public int AircraftId {get; set;}
    public string Registration {get; set;} = string.Empty;
    public string Model {get; set;} = string.Empty;
    public string Manufacturer {get; set;} = string.Empty;
    public AircraftStatus CurrentStatus {get; set;}
    public DateTime? LastUpdated {get; set;}
    public string Notes { get; set; }  = string.Empty;
}