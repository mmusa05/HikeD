using System.ComponentModel.DataAnnotations;

namespace HikeD.Models;

public class TripTracking
{
    [Key]
    public int TrackingId { get; set; }

    [Required]
    public int TripId { get; set; }

    [Required]
    public int UserId { get; set; }

    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public int SafeTimeLimitMinutes { get; set; }
    public double DistanceKm { get; set; }
    public double LastLatitude { get; set; }
    public double LastLongitude { get; set; }
    public double? PaceMinPerKm { get; set; }
    public string Status { get; set; } = "Active";
    public bool EmergencyAlerted { get; set; } = false;
}
