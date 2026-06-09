using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HikeD.Models;

public class Trail
{
    [Key]
    public int TrailId { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; }

    [Required]
    public string Location { get; set; }

    [Required]
    public string Difficulty { get; set; }

    [Range(0.1, 1000)]
    public double DistanceKm { get; set; }

    public double ElevationGain { get; set; }

    public string EstimatedTime { get; set; }

    [Required]
    public string Description { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string BestSeason { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation property — links trail to its images
    public ICollection<TrailImage> Images { get; set; } = new List<TrailImage>();
}