using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HikeD.Models;

public class Trip
{
    [Key]
    public int TripId { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; }

    [Required]
    public int TrailId { get; set; }

    [ForeignKey("TrailId")]
    public Trail Trail { get; set; }

    [Required]
    public DateTime TripDate { get; set; }

    public int DurationDays { get; set; }

    public string? WeatherCondition { get; set; }

    public double Temperature { get; set; }

    public double RainChance { get; set; }

    public string Status { get; set; }
}
