using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spring2026_Final_SkyPark.Data;
using Spring2026_Final_SkyPark.Models;

namespace Spring2026_Final_SkyPark.Controllers
{
    public class ParkingListingsController : Controller
    {
        private readonly ApplicationDbContext _db;
        
        private readonly IConfiguration _config;

        public ParkingListingsController(ApplicationDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        // Anyone (including anonymous) can browse
        public async Task<IActionResult> Browse(int? airportId, decimal? minPrice, decimal? maxPrice,
            bool? isCovered, string? searchTerm)
        {
            var query = _db.ParkingListings
                .Include(p => p.Airport)
                .Where(p => p.IsActive);

            if (airportId.HasValue)
                query = query.Where(p => p.AirportId == airportId.Value);

            if (minPrice.HasValue)
                query = query.Where(p => p.PricePerDay >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.PricePerDay <= maxPrice.Value);

            if (isCovered.HasValue)
                query = query.Where(p => p.IsCovered == isCovered.Value);

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(p =>
                    p.Title.Contains(searchTerm) ||
                    p.Description.Contains(searchTerm) ||
                    p.Address.Contains(searchTerm));

            var vm = new ParkingListingSearchViewModel
            {
                Results = await query.OrderBy(p => p.PricePerDay).ToListAsync(),
                Airports = await _db.Airports.OrderBy(a => a.IataCode).ToListAsync(),
                AirportId = airportId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                IsCovered = isCovered,
                SearchTerm = searchTerm
            };
            
            ViewBag.GoogleMapsKey = _config["ApiKeys:GoogleMaps"];

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var listing = await _db.ParkingListings
                .Include(p => p.Airport)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            if (listing == null) return NotFound();

            return View(listing);
        }
    }
}
