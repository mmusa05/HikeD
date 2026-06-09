using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HikeD.Models;

public class TripChecklist
{
    [Key]
    public int ChecklistId { get; set; }

    [Required]
    public int TripId { get; set; }

    [ForeignKey("TripId")]
    public Trip Trip { get; set; }

    [Required]
    public string ItemName { get; set; }

    public bool IsCompleted { get; set; }
}
