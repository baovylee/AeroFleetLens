namespace AeroFleetLens.ViewModels;


public class AnalyticsDashboardViewModel
{
    public int TotalAircraft  { get; set; }
    
    public int TotalManufacturers  { get; set; }
    
    public int TotalModels { get; set; }
    
    public double AverageFleetAge { get; set; }
    
    public int OldestAircraftAge { get; set; }
    
    public int YoungestAircraftAge{ get; set; }
    
    public int AvailableCount { get; set; }
    
    public int InFlightCount { get; set; }
    
    public int MaintenanceCount { get; set; }
    
    public int ParkedCount { get; set; }
    
    public double AvailabilityRate { get; set; }
    
    public double MaintenanceRate { get; set; }
    
    public double InFlightRate { get; set; }
    
    public double ParkedRate { get; set; }

    public List<ChartDataViewModel> ManufacturerDistribution { get; set; } = new();

    public List<ChartDataViewModel> ModelDistribution { get; set; } = new();
    
    public List<ChartDataViewModel> AgeDistribution { get; set; } = new();
    
    public List<ChartDataViewModel> StatusDistribution { get; set; } = new();
}