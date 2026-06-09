using System.ComponentModel.DataAnnotations;

namespace HikeD.Models;

public class RescueTeam
{
    [Key]
    public int TeamId { get; set; }

    [Required]
    public string TeamName { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string AvailabilityStatus { get; set; }
}
