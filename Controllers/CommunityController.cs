using Microsoft.AspNetCore.Mvc;
using HikeD.Models;
using Microsoft.EntityFrameworkCore;

namespace HikeD.Controllers;

public class CommunityController : Controller
{
    private readonly AppDbContext _db;

    public CommunityController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Community — load posts from DB
    public async Task<IActionResult> Index()
    {
        var posts = await _db.CommunityPosts
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        // Load author names for all posts
        var userIds = posts.Select(p => p.UserId).Distinct().ToList();
        var userNames = await _db.Users
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName);
        ViewBag.UserNames = userNames;

        return View(posts);
    }

    // GET /Community/CreatePost
    public IActionResult CreatePost() => View();

    // POST /Community/CreatePost
    [HttpPost]
    public async Task<IActionResult> CreatePost(string title, string content, string category)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        _db.CommunityPosts.Add(new CommunityPost
        {
            UserId = userId,
            Title = title,
            Content = content,
            Category = category,
            CreatedAt = DateTime.Now
        });

        await _db.SaveChangesAsync();
        return Redirect("/Community");
    }

    // GET /Community/PostDetails/5
    public async Task<IActionResult> PostDetails(int id)
    {
        var post = await _db.CommunityPosts.FirstOrDefaultAsync(p => p.PostId == id);
        if (post == null) return NotFound();

        // Load the author
        var author = await _db.Users.FindAsync(post.UserId);
        ViewBag.AuthorName = author?.FullName ?? "Unknown";

        var comments = await _db.CommunityComments
            .Where(c => c.PostId == id)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();
        ViewBag.Comments = comments;

        // Load commenter names
        var commentUserIds = comments.Select(c => c.UserId).Distinct().ToList();
        var commentUserNames = await _db.Users
            .Where(u => commentUserIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName);
        ViewBag.CommentUserNames = commentUserNames;

        ViewBag.LikeCount = await _db.PostLikes.CountAsync(l => l.PostId == id);

        // Other posts by same author
        ViewBag.MoreByAuthor = await _db.CommunityPosts
            .Where(p => p.UserId == post.UserId && p.PostId != id)
            .OrderByDescending(p => p.CreatedAt)
            .Take(3)
            .ToListAsync();

        return View(post);
    }

    // POST /Community/AddComment
    [HttpPost]
    public async Task<IActionResult> AddComment(int postId, string content)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        _db.CommunityComments.Add(new CommunityComment
        {
            PostId = postId,
            UserId = userId,
            Content = content,
            CreatedAt = DateTime.Now
        });

        await _db.SaveChangesAsync();
        return Redirect("/Community/PostDetails/" + postId);
    }

    // POST /Community/ToggleLike
    [HttpPost]
    public async Task<IActionResult> ToggleLike(int postId)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var existing = await _db.PostLikes.FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId);

        if (existing != null)
            _db.PostLikes.Remove(existing);
        else
            _db.PostLikes.Add(new PostLike { PostId = postId, UserId = userId });

        await _db.SaveChangesAsync();
        return Redirect("/Community/PostDetails/" + postId);
    }

    // GET /Community/MyPosts
    public async Task<IActionResult> MyPosts()
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var posts = await _db.CommunityPosts
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(posts);
    }

    // POST /Community/DeletePost/5
    [HttpPost]
    public async Task<IActionResult> DeletePost(int id)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var post = await _db.CommunityPosts.FirstOrDefaultAsync(p => p.PostId == id && p.UserId == userId);

        if (post != null)
        {
            _db.CommunityPosts.Remove(post);
            await _db.SaveChangesAsync();
        }

        return Redirect("/Community/MyPosts");
    }

    // GET /Community/EditPost/5
    public async Task<IActionResult> EditPost(int id)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var post = await _db.CommunityPosts.FirstOrDefaultAsync(p => p.PostId == id && p.UserId == userId);
        if (post == null) return NotFound();

        return View(post);
    }

    // POST /Community/EditPost/5
    [HttpPost]
    public async Task<IActionResult> EditPost(int id, string title, string content, string category)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var post = await _db.CommunityPosts.FirstOrDefaultAsync(p => p.PostId == id && p.UserId == userId);
        if (post == null) return NotFound();

        post.Title = title;
        post.Content = content;
        post.Category = category;
        await _db.SaveChangesAsync();

        return Redirect("/Community/MyPosts");
    }

    private int GetUserId()
    {
        var raw = HttpContext.Session.GetString("UserId");
        return int.TryParse(raw, out int id) ? id : 0;
    }
}
