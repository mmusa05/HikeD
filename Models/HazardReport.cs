using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HikeD.Models;

public class HazardReport
{
    [Key]
    public int HazardId { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; }

    [Required]
    public int TrailId { get; set; }

    [ForeignKey("TrailId")]
    public Trail Trail { get; set; }

    [Required]
    public string HazardType { get; set; }

    [Required]
    public string Severity { get; set; }

    public string Description { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string ImagePath { get; set; }

    public string Status { get; set; }
}
