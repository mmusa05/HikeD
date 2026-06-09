using Microsoft.AspNetCore.Mvc;
using HikeD.Models;
using Microsoft.EntityFrameworkCore;

namespace HikeD.Controllers;

public class TripController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public TripController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    // GET /Trip
    public async Task<IActionResult> Index()
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var trips = await _db.Trips
            .Include(t => t.Trail)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.TripDate)
            .ToListAsync();

        return View(trips);
    }

    // GET /Trip/Create
    public async Task<IActionResult> Create()
    {
        if (GetUserId() == 0) return Redirect("/Auth/Login");
        ViewBag.Trails = await _db.Trails.Where(t => t.IsActive).ToListAsync();
        ViewBag.GoogleMapsApiKey = _config["GoogleMapsApiKey"] ?? "";
        ViewBag.OpenWeatherApiKey = _config["OpenWeatherApiKey"] ?? "";
        return View();
    }

    // POST /Trip/Create
    [HttpPost]
    public async Task<IActionResult> Create(int trailId, DateTime tripDate, int durationDays, string weatherCondition)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var trip = new Trip
        {
            UserId = userId,
            TrailId = trailId,
            TripDate = tripDate,
            DurationDays = durationDays,
            WeatherCondition = weatherCondition ?? "Unavailable",
            Status = "Upcoming"
        };

        _db.Trips.Add(trip);
        await _db.SaveChangesAsync();
        return Redirect("/Trip");
    }

    // POST /Trip/Delete/5
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var trip = await _db.Trips.FirstOrDefaultAsync(t => t.TripId == id && t.UserId == userId);
        if (trip != null)
        {
            _db.Trips.Remove(trip);
            await _db.SaveChangesAsync();
        }
        return Redirect("/Trip");
    }

    private int GetUserId()
    {
        var raw = HttpContext.Session.GetString("UserId");
        return int.TryParse(raw, out int id) ? id : 0;
    }
}