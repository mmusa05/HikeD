using Microsoft.AspNetCore.Mvc;
using HikeD.Models;
using Microsoft.EntityFrameworkCore;

namespace HikeD.Controllers;

public class EmergencyController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public EmergencyController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    // GET /Emergency
    public async Task<IActionResult> Index()
    {
        if (GetUserId() == 0) return Redirect("/Auth/Login");
        ViewBag.Trails = await _db.Trails.Where(t => t.IsActive).ToListAsync();
        ViewBag.GoogleMapsApiKey = _config["GoogleMapsApiKey"] ?? "";
        return View();
    }

    // POST /Emergency/Report
    [HttpPost]
    public async Task<IActionResult> Report(string emergencyType, string description, double latitude, double longitude, string injurySeverity, int? trailId)
    {
        int userId = GetUserId();
        if (userId == 0) return Json(new { success = false, error = "Not logged in" });

        _db.Emergencies.Add(new Emergency
        {
            UserId = userId,
            TrailId = trailId,
            EmergencyType = emergencyType,
            Description = description,
            Latitude = latitude,
            Longitude = longitude,
            InjurySeverity = injurySeverity,
            Status = "Active"
        });

        await _db.SaveChangesAsync();
        return Json(new { success = true });
    }

    // GET /Emergency/AdminView
    public async Task<IActionResult> AdminView()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var emergencies = await _db.Emergencies
            .Include(e => e.User)
            .Include(e => e.Trail)
            .Include(e => e.AssignedTeam)
            .OrderByDescending(e => e.EmergencyId)
            .ToListAsync();

        // Seed hardcoded rescue teams if none exist
        if (!_db.RescueTeams.Any())
        {
            _db.RescueTeams.AddRange(new List<RescueTeam>
            {
                new RescueTeam { TeamName = "Alpha Rescue Unit",   Latitude = 33.7294, Longitude = 73.0931, AvailabilityStatus = "Available" },
                new RescueTeam { TeamName = "Bravo Mountain Team", Latitude = 33.7550, Longitude = 73.1200, AvailabilityStatus = "Available" },
                new RescueTeam { TeamName = "Charlie Swift Team",  Latitude = 33.6940, Longitude = 73.0600, AvailabilityStatus = "Available" },
                new RescueTeam { TeamName = "Delta Trail Rangers", Latitude = 33.7800, Longitude = 73.0700, AvailabilityStatus = "Available" },
                new RescueTeam { TeamName = "Echo Summit Rescue",  Latitude = 33.7100, Longitude = 73.1500, AvailabilityStatus = "Available" },
            });
            await _db.SaveChangesAsync();
        }

        ViewBag.RescueTeams = await _db.RescueTeams.ToListAsync();
        ViewBag.GoogleMapsApiKey = _config["GoogleMapsApiKey"] ?? "";
        ViewBag.OpenWeatherApiKey = _config["OpenWeatherApiKey"] ?? "";
        return View(emergencies);
    }

    // GET /Emergency/GetNearestTeam?emergencyId=5
    [HttpGet]
    public async Task<IActionResult> GetNearestTeam(int emergencyId)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Json(new { success = false });

        var emergency = await _db.Emergencies.FindAsync(emergencyId);
        if (emergency == null) return Json(new { success = false, error = "Not found" });

        var teams = await _db.RescueTeams.ToListAsync();
        if (!teams.Any()) return Json(new { success = false, error = "No teams" });

        var nearest = teams
            .Select(t => new {
                team = t,
                dist = HaversineKm(emergency.Latitude, emergency.Longitude, t.Latitude, t.Longitude)
            })
            .OrderBy(x => x.dist)
            .First();

        return Json(new {
            success = true,
            teamId = nearest.team.TeamId,
            teamName = nearest.team.TeamName,
            distanceKm = Math.Round(nearest.dist, 2),
            teamLat = nearest.team.Latitude,
            teamLng = nearest.team.Longitude,
            allTeams = teams.Select(t => new {
                t.TeamId, t.TeamName, t.Latitude, t.Longitude, t.AvailabilityStatus,
                distKm = Math.Round(HaversineKm(emergency.Latitude, emergency.Longitude, t.Latitude, t.Longitude), 2)
            }).OrderBy(t => t.distKm)
        });
    }

    // POST /Emergency/Resolve
    [HttpPost]
    public async Task<IActionResult> Resolve(int id)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var emergency = await _db.Emergencies.FindAsync(id);
        if (emergency != null)
        {
            emergency.Status = "Resolved";
            await _db.SaveChangesAsync();
        }
        return Redirect("/Emergency/AdminView");
    }

    // POST /Emergency/AssignTeam
    [HttpPost]
    public async Task<IActionResult> AssignTeam(int emergencyId, int teamId)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var emergency = await _db.Emergencies.FindAsync(emergencyId);
        if (emergency != null)
        {
            emergency.AssignedTeamId = teamId;
            emergency.Status = "Responding";
            await _db.SaveChangesAsync();
        }
        return Redirect("/Emergency/AdminView");
    }

    // Haversine distance in km
    private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private int GetUserId()
    {
        var raw = HttpContext.Session.GetString("UserId");
        return int.TryParse(raw, out int id) ? id : 0;
    }
}
