using Microsoft.AspNetCore.Mvc;
using HikeD.Models;
using Microsoft.EntityFrameworkCore;

namespace HikeD.Controllers;

public class TrackTripController : Controller
{
    private readonly AppDbContext _db;

    public TrackTripController(AppDbContext db)
    {
        _db = db;
    }

    // GET /TrackTrip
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

    // GET /TrackTrip/Track/5
    public async Task<IActionResult> Track(int id)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var trip = await _db.Trips
            .Include(t => t.Trail)
            .FirstOrDefaultAsync(t => t.TripId == id && t.UserId == userId);

        if (trip == null) return NotFound();

        var existing = await _db.TripTrackings
            .FirstOrDefaultAsync(tt => tt.TripId == id && tt.UserId == userId && tt.Status == "Active");

        ViewBag.ExistingTracking = existing;
        return View(trip);
    }

    // POST /TrackTrip/Start
    [HttpPost]
    public async Task<IActionResult> Start([FromBody] StartTrackingRequest req)
    {
        int userId = GetUserId();
        if (userId == 0) return Unauthorized();

        var tracking = new TripTracking
        {
            TripId = req.TripId,
            UserId = userId,
            StartedAt = DateTime.UtcNow,
            SafeTimeLimitMinutes = req.SafeTimeLimitMinutes,
            LastLatitude = req.Latitude,
            LastLongitude = req.Longitude,
            Status = "Active"
        };

        _db.TripTrackings.Add(tracking);
        await _db.SaveChangesAsync();

        return Json(new { trackingId = tracking.TrackingId });
    }

    // POST /TrackTrip/Update
    [HttpPost]
    public async Task<IActionResult> Update([FromBody] UpdateTrackingRequest req)
    {
        int userId = GetUserId();
        var tracking = await _db.TripTrackings.FindAsync(req.TrackingId);
        if (tracking == null) return NotFound();
        if (tracking.UserId != userId) return Forbid();

        tracking.LastLatitude = req.Latitude;
        tracking.LastLongitude = req.Longitude;
        tracking.DistanceKm = req.DistanceKm;
        tracking.PaceMinPerKm = req.PaceMinPerKm;

        await _db.SaveChangesAsync();
        return Ok();
    }

    // POST /TrackTrip/End
    [HttpPost]
    public async Task<IActionResult> End([FromBody] EndTrackingRequest req)
    {
        int userId = GetUserId();
        var tracking = await _db.TripTrackings.FindAsync(req.TrackingId);
        if (tracking == null) return NotFound();
        if (tracking.UserId != userId) return Forbid();

        tracking.EndedAt = DateTime.UtcNow;
        tracking.Status = "Completed";

        await _db.SaveChangesAsync();
        return Ok();
    }

    // POST /TrackTrip/Extend
    [HttpPost]
    public async Task<IActionResult> Extend([FromBody] ExtendTrackingRequest req)
    {
        int userId = GetUserId();
        var tracking = await _db.TripTrackings.FindAsync(req.TrackingId);
        if (tracking == null) return NotFound();
        if (tracking.UserId != userId) return Forbid();

        tracking.SafeTimeLimitMinutes += 30;
        await _db.SaveChangesAsync();

        return Json(new { newLimitMinutes = tracking.SafeTimeLimitMinutes });
    }

    // POST /TrackTrip/TriggerEmergency
    [HttpPost]
    public async Task<IActionResult> TriggerEmergency([FromBody] EmergencyTriggerRequest req)
    {
        int userId = GetUserId();
        if (userId == 0) return Unauthorized();

        var tracking = await _db.TripTrackings.FindAsync(req.TrackingId);
        if (tracking == null) return NotFound();
        if (tracking.UserId != userId) return Forbid();

        if (tracking.EmergencyAlerted) return Ok(new { alreadySent = true });

        tracking.EmergencyAlerted = true;
        tracking.Status = "EmergencyTriggered";

        // Load trip separately (no navigation property)
        var trip = await _db.Trips.FindAsync(tracking.TripId);

        var emergency = new Emergency
        {
            UserId = tracking.UserId,
            TrailId = trip?.TrailId,
            EmergencyType = "Overdue Hiker",
            Description = $"Hiker did not end their trip within the {tracking.SafeTimeLimitMinutes}-minute safe time limit. Auto-alert triggered.",
            Latitude = tracking.LastLatitude,
            Longitude = tracking.LastLongitude,
            InjurySeverity = "Unknown",
            Status = "Pending"
        };

        _db.Emergencies.Add(emergency);
        await _db.SaveChangesAsync();

        return Ok(new { alreadySent = false, emergencyId = emergency.EmergencyId });
    }

    private int GetUserId()
    {
        var raw = HttpContext.Session.GetString("UserId");
        return int.TryParse(raw, out int id) ? id : 0;
    }
}

// ---- Request DTOs ----

public class StartTrackingRequest
{
    public int TripId { get; set; }
    public int SafeTimeLimitMinutes { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

public class UpdateTrackingRequest
{
    public int TrackingId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double DistanceKm { get; set; }
    public double? PaceMinPerKm { get; set; }
}

public class EndTrackingRequest
{
    public int TrackingId { get; set; }
}

public class ExtendTrackingRequest
{
    public int TrackingId { get; set; }
}

public class EmergencyTriggerRequest
{
    public int TrackingId { get; set; }
}
