using System.ComponentModel.DataAnnotations;

namespace HikeD.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }

    [Required]
    public string Role { get; set; }

    public string ExperienceLevel { get; set; }

    public string EmergencyContact { get; set; }

    public string ProfileImage { get; set; }
}
