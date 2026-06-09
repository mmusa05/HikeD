using HikeD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HikeD.Controllers;

public class DashboardController : Controller
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return Redirect("/Auth/Login");

        ViewBag.TotalUsers = await _db.Users.CountAsync();
        ViewBag.ActiveTrails = await _db.Trails.CountAsync(t => t.IsActive);
        ViewBag.OpenHazards = await _db.HazardReports.CountAsync(h => h.Status == "Pending");
        ViewBag.ActiveEmergencies = await _db.Emergencies.CountAsync(e => e.Status == "Active");

        return View();
    }
}