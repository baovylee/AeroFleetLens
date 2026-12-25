namespace AeroFleetLens.Models;

public class Aircraft
{
    // Add id
    public int Id { get; set; }
    
    // Add registration
    public string Registration { get; set; } = string.Empty;
    
    // Add model
    public string Model { get; set; } = string.Empty;
    
    // Add manufacturer
    public string Manufacturer { get; set; } = string.Empty;
    
    // Add manufacturing year
    public int ManufacturingYear { get; set; }

    // Add serial number
    public string SerialNumber { get; set; } = string.Empty;
    
    // add age
    public int Age => DateTime.Now.Year - ManufacturingYear;
    
    // add delivery date
    public DateTime DeliveryDate { get; set; }
    
    // add imageURL
    public string ImageUrl { get; set; } = string.Empty;
    
    public ICollection<StatusHistory> StatusHistories { get; set; } = new List<StatusHistory>();
}