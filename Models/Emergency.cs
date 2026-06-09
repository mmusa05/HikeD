using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HikeD.Models;

public class Emergency
{
    [Key]
    public int EmergencyId { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; }

    public int? TrailId { get; set; }

    [ForeignKey("TrailId")]
    public Trail Trail { get; set; }

    [Required]
    public string EmergencyType { get; set; }

    public string Description { get; set; }

    [Required]
    public double Latitude { get; set; }

    [Required]
    public double Longitude { get; set; }

    public string InjurySeverity { get; set; }

    public string Status { get; set; }

    public int? AssignedTeamId { get; set; }

    [ForeignKey("AssignedTeamId")]
    public RescueTeam AssignedTeam { get; set; }
}
