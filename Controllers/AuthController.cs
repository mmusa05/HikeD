using Microsoft.AspNetCore.Mvc;
using HikeD.Models;
using Microsoft.EntityFrameworkCore;

namespace HikeD.Controllers;

public class AuthController : Controller
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password, string role)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

        if (user == null)
        {
            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        if (user.Role != role)
        {
            ViewBag.Error = $"This account is not registered as {role}.";
            return View();
        }

        HttpContext.Session.SetString("UserId", user.Id.ToString());
        HttpContext.Session.SetString("FullName", user.FullName);
        HttpContext.Session.SetString("Role", user.Role);

        return user.Role == "Admin"
            ? Redirect("/Dashboard")
            : Redirect("/Trail");
    }

    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(string fullName, string email, string password, string experienceLevel, string emergencyContact)
    {
        bool exists = await _db.Users.AnyAsync(u => u.Email == email);
        if (exists)
        {
            ViewBag.Error = "Email already registered.";
            return View();
        }

        _db.Users.Add(new User
        {
            FullName = fullName,
            Email = email,
            Password = password,
            Role = "User",
            ExperienceLevel = experienceLevel,
            EmergencyContact = emergencyContact,
            ProfileImage = "img.png",
        });

        await _db.SaveChangesAsync();
        return Redirect("/Auth/Login");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return Redirect("/Auth/Login");
    }

}
