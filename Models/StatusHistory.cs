namespace AeroFleetLens.Models;

public class StatusHistory
{
    public int Id { get; set; }
    public int AircraftId { get; set; }
    public Aircraft Aircraft { get; set; } = null!;
    public AircraftStatus Status { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    public string Notes { get; set; } = string.Empty;

}