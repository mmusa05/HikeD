using Microsoft.AspNetCore.Mvc;
using HikeD.Models;
using Microsoft.EntityFrameworkCore;

namespace HikeD.Controllers;

public class MarketplaceController : Controller
{
    private readonly AppDbContext _db;

    public MarketplaceController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Marketplace
    public async Task<IActionResult> Index()
    {
        if (GetUserId() == 0) return Redirect("/Auth/Login");
        var listings = await _db.MarketplaceListings
            .Where(l => l.Status == "Active")
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        return View(listings);
    }

    // GET /Marketplace/ListingDetails/5
    public async Task<IActionResult> ListingDetails(int id)
    {
        if (GetUserId() == 0) return Redirect("/Auth/Login");
        var listing = await _db.MarketplaceListings.FirstOrDefaultAsync(l => l.ListingId == id);
        if (listing == null) return NotFound();

        // Load seller name for the view
        var seller = await _db.Users.FindAsync(listing.UserId);
        ViewBag.SellerName = seller?.FullName ?? "Unknown Seller";

        return View(listing);
    }

    // GET /Marketplace/CreateListing
    public IActionResult CreateListing()
    {
        if (GetUserId() == 0) return Redirect("/Auth/Login");
        return View();
    }

    // POST /Marketplace/CreateListing
    [HttpPost]
    public async Task<IActionResult> CreateListing(string title, string description, decimal price, string category, string condition, string contactInfo)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        _db.MarketplaceListings.Add(new MarketplaceListing
        {
            UserId = userId,
            Title = title,
            Description = description,
            Price = price,
            Category = category,
            Condition = condition,
            ContactInfo = contactInfo,
            Status = "Active",
            CreatedAt = DateTime.Now
        });

        await _db.SaveChangesAsync();
        return Redirect("/Marketplace");
    }

    // GET /Marketplace/MyListings
    public async Task<IActionResult> MyListings()
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var listings = await _db.MarketplaceListings
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        return View(listings);
    }

    // POST /Marketplace/DeleteListing/5
    [HttpPost]
    public async Task<IActionResult> DeleteListing(int id)
    {
        int userId = GetUserId();
        if (userId == 0) return Redirect("/Auth/Login");

        var listing = await _db.MarketplaceListings.FirstOrDefaultAsync(l => l.ListingId == id && l.UserId == userId);

        if (listing != null)
        {
            _db.MarketplaceListings.Remove(listing);
            await _db.SaveChangesAsync();
        }

        return Redirect("/Marketplace/MyListings");
    }

    private int GetUserId()
    {
        var raw = HttpContext.Session.GetString("UserId");
        return int.TryParse(raw, out int id) ? id : 0;
    }
}
