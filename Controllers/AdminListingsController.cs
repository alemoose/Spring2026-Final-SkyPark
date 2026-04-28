using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Spring2026_Final_SkyPark.Data;
using Spring2026_Final_SkyPark.Models;

namespace Spring2026_Final_SkyPark.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminListingsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminListingsController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var listings = await _db.ParkingListings
                .Include(p => p.Airport)
                .OrderBy(p => p.Airport!.IataCode)
                .ThenBy(p => p.Title)
                .ToListAsync();

            return View(listings);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateAirportsDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ParkingListing listing)
        {
            if (ModelState.IsValid)
            {
                listing.CreatedAt = DateTime.UtcNow;
                _db.ParkingListings.Add(listing);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Listing \"{listing.Title}\" created.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateAirportsDropdown(listing.AirportId);
            return View(listing);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var listing = await _db.ParkingListings.FindAsync(id);
            if (listing == null) return NotFound();

            await PopulateAirportsDropdown(listing.AirportId);
            return View(listing);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ParkingListing listing)
        {
            if (id != listing.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _db.ParkingListings.FindAsync(id);
                    if (existing == null) return NotFound();

                    existing.Title = listing.Title;
                    existing.Description = listing.Description;
                    existing.Address = listing.Address;
                    existing.PricePerDay = listing.PricePerDay;
                    existing.MaxVehicles = listing.MaxVehicles;
                    existing.IsCovered = listing.IsCovered;
                    existing.Latitude = listing.Latitude;
                    existing.Longitude = listing.Longitude;
                    existing.AirportId = listing.AirportId;
                    existing.AvailableFrom = listing.AvailableFrom;
                    existing.IsActive = listing.IsActive;

                    await _db.SaveChangesAsync();
                    TempData["Success"] = $"Listing \"{listing.Title}\" updated.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _db.ParkingListings.AnyAsync(p => p.Id == id)) return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await PopulateAirportsDropdown(listing.AirportId);
            return View(listing);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var listing = await _db.ParkingListings
                .Include(p => p.Airport)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (listing == null) return NotFound();
            return View(listing);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var listing = await _db.ParkingListings.FindAsync(id);
            if (listing != null)
            {
                _db.ParkingListings.Remove(listing);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Listing \"{listing.Title}\" deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateAirportsDropdown(int selectedId = 0)
        {
            var airports = await _db.Airports.OrderBy(a => a.IataCode).ToListAsync();
            ViewBag.AirportId = new SelectList(airports, "Id", "IataCode", selectedId);
            ViewBag.AirportsFull = airports;
        }
    }
}
