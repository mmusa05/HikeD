using Microsoft.AspNetCore.Mvc;
using HikeD.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace HikeD.Controllers;

public class HazardController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly HttpClient _httpClient;

    public HazardController(AppDbContext db, IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        _db = db;
        _config = config;
        _httpClient = httpClientFactory.CreateClient();
    }

    // GET /Hazard
    public async Task<IActionResult> Index()
    {
        if (GetUserId() == 0) return Redirect("/Auth/Login");
        var hazards = await _db.HazardReports
            .Include(h => h.Trail)
            .Include(h => h.User)
            .Where(h => h.Status == "Pending" || h.Status == "Active")
            .OrderByDescending(h => h.HazardId)
            .ToListAsync();
        return View(hazards);
    }

    // GET /Hazard/GetAIHazards — called via AJAX when user opens Official Hazards tab
    [HttpGet]
    [HttpGet]
    public async Task<IActionResult> GetAIHazards()
    {
        if (GetUserId() == 0) return Unauthorized();

        try
        {
            var trails = await _db.Trails
                .Where(t => t.IsActive)
                .Select(t => new { t.Name, t.Location })
                .ToListAsync();

            var trailList = trails.Any()
                ? string.Join(", ", trails.Select(t => t.Name))
                : "K2, Nanga Parbat, Miranjani, Mushkpuri";

            var groqApiKey = _config["GroqApiKey"] ?? "";

            var prompt = $"You are a hiking safety AI. List up to 5 general trail hazards that hikers in Pakistan should currently be aware of (within the last month). Reply with a JSON array only. Each item must have: trailName (or region name), location, hazardName, severity (High/Medium/Low), description (max 15 words), source, dateReported. If no recent hazards exist return exactly: []";

            var requestBody = new
            {
                model = "llama-3.1-8b-instant",
                max_tokens = 600,
                messages = new[]
                {
                new { role = "system", content = "Reply only with a valid JSON array. No markdown. No explanation." },
                new { role = "user", content = prompt }
            }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
            request.Headers.Add("Authorization", $"Bearer {groqApiKey}");
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                return StatusCode(500, new { error = "Groq API error", detail = errorBody });
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);

            var textContent = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "[]";

            textContent = textContent.Trim();

            var startIndex = textContent.IndexOf('[');
            var endIndex = textContent.LastIndexOf(']');
            if (startIndex >= 0 && endIndex >= 0)
                textContent = textContent.Substring(startIndex, endIndex - startIndex + 1);

            using var hazardsDoc = JsonDocument.Parse(textContent);
            return Content(textContent, "application/json");
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    // GET /Hazard/AdminView
    public async Task<IActionResult> AdminView()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var hazards = await _db.HazardReports
            .Include(h => h.Trail)
            .Include(h => h.User)
            .OrderByDescending(h => h.HazardId)
            .ToListAsync();
        return View(hazards);
    }

    // GET /Hazard/Create
    public async Task<IActionResult> Create()
    {
        if (GetUserId() == 0) return Redirect("/Auth/Login");
        ViewBag.Trails = await _db.Trails.Where(t => t.IsActive).ToListAsync();
        ViewBag.GoogleMapsApiKey = _config["GoogleMapsApiKey"] ?? "";
        return View();
    }

    // POST /Hazard/Create
    [HttpPost]
    public async Task<IActionResult> Create(int trailId, string hazardType, string severity, string description, double latitude, double longitude)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        _db.HazardReports.Add(new HazardReport
        {
            UserId = userId,
            TrailId = trailId,
            HazardType = hazardType,
            Severity = severity,
            Description = description,
            Latitude = latitude,
            Longitude = longitude,
            Status = "Pending"
        });

        await _db.SaveChangesAsync();
        return Redirect("/Hazard");
    }

    // POST /Hazard/UpdateStatus/5
    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var hazard = await _db.HazardReports.FindAsync(id);
        if (hazard != null)
        {
            hazard.Status = status;
            await _db.SaveChangesAsync();
        }
        return Redirect("/Hazard/AdminView");
    }

    // POST /Hazard/Delete/5
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        var hazard = await _db.HazardReports.FindAsync(id);
        if (hazard != null)
        {
            _db.HazardReports.Remove(hazard);
            await _db.SaveChangesAsync();
        }
        return Redirect("/Hazard/AdminView");
    }

    private int GetUserId()
    {
        var raw = HttpContext.Session.GetString("UserId");
        return int.TryParse(raw, out int id) ? id : 0;
    }
}