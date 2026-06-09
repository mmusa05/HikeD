using Microsoft.AspNetCore.Mvc;
using HikeD.Models;
using Microsoft.EntityFrameworkCore;

namespace HikeD.Controllers;

public class TrailController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;

    public TrailController(AppDbContext db, IWebHostEnvironment env, IConfiguration config)
    {
        _db = db;
        _env = env;
        _config = config;
    }

    // GET /Trail — users explore active trails
    public async Task<IActionResult> Index()
    {
        var trails = await _db.Trails
            .Where(t => t.IsActive)
            .Include(t => t.Images)
            .ToListAsync();

        return View(trails);
    }

    // GET /Trail/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var trail = await _db.Trails
            .Include(t => t.Images)
            .FirstOrDefaultAsync(t => t.TrailId == id);

        if (trail == null)
            return NotFound();

        ViewBag.GoogleMapsApiKey = _config["GoogleMapsApiKey"] ?? "";
        return View(trail);
    }

    // GET /Trail/AdminView — admin sees all trails
    public async Task<IActionResult> AdminView()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var trails = await _db.Trails.ToListAsync();
        return View(trails);
    }

    // GET /Trail/Create
    public IActionResult Create()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        ViewBag.GoogleMapsApiKey = _config["GoogleMapsApiKey"] ?? "";
        return View();
    }

    // POST /Trail/Create
    [HttpPost]
    public async Task<IActionResult> Create(string name, string location, string difficulty,
        double distanceKm, double elevationGain, string estimatedTime,
        string description, double latitude, double longitude,
        string bestSeason, bool isActive, List<IFormFile> images)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var trail = new Trail
        {
            Name = name,
            Location = location,
            Difficulty = difficulty,
            DistanceKm = distanceKm,
            ElevationGain = elevationGain,
            EstimatedTime = estimatedTime,
            Description = description,
            Latitude = latitude,
            Longitude = longitude,
            BestSeason = bestSeason,
            IsActive = isActive
        };

        _db.Trails.Add(trail);
        await _db.SaveChangesAsync();

        if (images != null && images.Count > 0)
            await SaveImages(trail.TrailId, images);

        return Redirect("/Trail/AdminView");
    }

    // GET /Trail/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var trail = await _db.Trails
            .Include(t => t.Images)
            .FirstOrDefaultAsync(t => t.TrailId == id);

        if (trail == null)
            return NotFound();

        ViewBag.GoogleMapsApiKey = _config["GoogleMapsApiKey"] ?? "";
        return View(trail);
    }

    // POST /Trail/Edit/5
    [HttpPost]
    public async Task<IActionResult> Edit(int id, string name, string location, string difficulty,
        double distanceKm, double elevationGain, string estimatedTime,
        string description, double latitude, double longitude,
        string bestSeason, bool isActive,
        List<IFormFile> images, List<int> deleteImageIds)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var trail = await _db.Trails
            .Include(t => t.Images)
            .FirstOrDefaultAsync(t => t.TrailId == id);

        if (trail == null)
            return NotFound();

        trail.Name = name;
        trail.Location = location;
        trail.Difficulty = difficulty;
        trail.DistanceKm = distanceKm;
        trail.ElevationGain = elevationGain;
        trail.EstimatedTime = estimatedTime;
        trail.Description = description;
        trail.Latitude = latitude;
        trail.Longitude = longitude;
        trail.BestSeason = bestSeason;
        trail.IsActive = isActive;

        if (deleteImageIds != null && deleteImageIds.Count > 0)
        {
            foreach (var imgId in deleteImageIds)
            {
                var img = trail.Images.FirstOrDefault(i => i.ImageId == imgId);
                if (img != null)
                {
                    DeleteImageFile(img.ImagePath);
                    _db.TrailImages.Remove(img);
                }
            }
        }

        if (images != null && images.Count > 0)
            await SaveImages(trail.TrailId, images);

        await _db.SaveChangesAsync();
        return Redirect("/Trail/AdminView");
    }

    // POST /Trail/Delete/5
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var trail = await _db.Trails
            .Include(t => t.Images)
            .FirstOrDefaultAsync(t => t.TrailId == id);

        if (trail != null)
        {
            foreach (var img in trail.Images)
                DeleteImageFile(img.ImagePath);

            _db.Trails.Remove(trail);
            await _db.SaveChangesAsync();
        }

        return Redirect("/Trail/AdminView");
    }

    // POST /Trail/SetPrimaryImage
    [HttpPost]
    public async Task<IActionResult> SetPrimaryImage(int imageId, int trailId)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var trailImages = await _db.TrailImages
            .Where(i => i.TrailId == trailId)
            .ToListAsync();

        foreach (var img in trailImages)
            img.IsPrimary = false;

        var target = trailImages.FirstOrDefault(i => i.ImageId == imageId);
        if (target != null)
            target.IsPrimary = true;

        await _db.SaveChangesAsync();
        return Redirect($"/Trail/Edit/{trailId}");
    }

    // ── Helpers ─────────────────────────────────────────────

    private async Task SaveImages(int trailId, List<IFormFile> files)
    {
        var uploadFolder = Path.Combine(_env.WebRootPath, "uploads", "trails");
        Directory.CreateDirectory(uploadFolder);

        bool isFirst = !_db.TrailImages.Any(i => i.TrailId == trailId);

        foreach (var file in files)
        {
            if (file.Length == 0) continue;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            if (!allowed.Contains(ext)) continue;

            var fileName = $"{trailId}_{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            _db.TrailImages.Add(new TrailImage
            {
                TrailId = trailId,
                ImagePath = $"/uploads/trails/{fileName}",
                IsPrimary = isFirst
            });

            isFirst = false;
        }

        await _db.SaveChangesAsync();
    }

    private void DeleteImageFile(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath)) return;
        var fullPath = Path.Combine(_env.WebRootPath, imagePath.TrimStart('/'));
        if (System.IO.File.Exists(fullPath))
            System.IO.File.Delete(fullPath);
    }
}
