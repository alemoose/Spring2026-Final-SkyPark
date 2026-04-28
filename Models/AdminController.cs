using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spring2026_Final_SkyPark.Data;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Reports()
    {
        var revenueByAirport = await _db.Reservations
            .Include(r => r.Listing)
            .ThenInclude(l => l.Airport)
            .GroupBy(r => r.Listing.Airport.Name)
            .Select(g => new
            {
                Airport = g.Key,
                Revenue = g.Sum(x => x.TotalPrice)
            })
            .ToListAsync();

        var topListings = await _db.Reservations
            .GroupBy(r => r.ListingId)
            .Select(g => new
            {
                ListingId = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        return View((revenueByAirport, topListings));
    }
}