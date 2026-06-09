using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HikeD.Models;

public class TrailImage
{
    [Key]
    public int ImageId { get; set; }

    [Required]
    public int TrailId { get; set; }

    [ForeignKey("TrailId")]
    public Trail Trail { get; set; }

    [Required]
    public string ImagePath { get; set; }

    public bool IsPrimary { get; set; }
}
