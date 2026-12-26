using System.ComponentModel.DataAnnotations;
using AeroFleetLens.Models;
namespace AeroFleetLens.ViewModels;

public class UpdateStatusViewModel
{
   [Range(1, int.MaxValue)]
   public int AircraftId { get; set; }

   public string Registration { get; set; } = string.Empty;
   
   public string Model { get; set; } = string.Empty;
   
   public AircraftStatus CurrentStatus { get; set; }
   
   [Required(ErrorMessage = "Please select a status.")]
   [EnumDataType(typeof(AircraftStatus))]
   public AircraftStatus? NewStatus { get; set; }
   
   [StringLength(500)]
   public string? Notes { get; set; }

}