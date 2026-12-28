namespace AeroFleetLens.ViewModels;

public class DailyStatusViewModel
{
    public string Date { get; set; } = string.Empty;
    
    public int TotalAircraft { get; set; }
    
    public int AvailableCount { get; set; }
    
    public int InFlightCount { get; set; }
    
    public int MaintenanceCount { get; set; }
    
    public int ParkedCount { get; set; }
    
    public double? AvailabilityRate { get; set; }
    
    public double? MaintenanceRate { get; set; }
    
    public double? InFlightRate { get; set; }
    
    public double? ParkedRate { get; set; }
    
}