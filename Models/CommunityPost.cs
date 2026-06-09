using System.ComponentModel.DataAnnotations;

namespace HikeD.Models;

public class CommunityPost
{
    [Key]
    public int PostId { get; set; }
    public int UserId { get; set; }
    [Required] public string Title { get; set; }
    [Required] public string Content { get; set; }
    public string? Category { get; set; }
    public string? ImagePath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class CommunityComment
{
    [Key]
    public int CommentId { get; set; }
    public int PostId { get; set; }
    public int UserId { get; set; }
    [Required] public string Content { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class PostLike
{
    [Key]
    public int LikeId { get; set; }
    public int PostId { get; set; }
    public int UserId { get; set; }
}
