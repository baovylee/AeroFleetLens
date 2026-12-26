namespace AeroFleetLens.ViewModels;
using AeroFleetLens.Models;

public class AircraftHistoryViewModel
{
    public int AircraftId { get; set; }
    public string Registration { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public AircraftStatus CurrentStatus {get; set;}
    public List<StatusHistory> Histories { get; set; } = new();
}