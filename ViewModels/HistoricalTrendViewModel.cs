namespace AeroFleetLens.ViewModels;

public class HistoricalTrendViewModel
{
    public int Days { get; set; }
    
    public string StartDate { get; set; } = string.Empty;
    
    public string EndDate { get; set; } = string.Empty;
    
    public int DaysWithData { get; set; }
    
    public double? AverageAvailabilityRate { get; set; }
    
    public double? AverageMaintenanceRate { get; set; }
    
    public double? HighestAvailabilityRate { get; set; }
    
    public double? LowestAvailabilityRate { get; set; }

    public List<DailyStatusViewModel> DailyStatuses { get; set; } = new();
}