using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spring2026_Final_SkyPark.Data;
using Spring2026_Final_SkyPark.Models;
using System.Security.Claims;

namespace Spring2026_Final_SkyPark.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ReservationsController(ApplicationDbContext db)
        {
            _db = db;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            var reservations = await _db.Reservations
                .Include(r => r.Listing)
                    .ThenInclude(l => l!.Airport)
                .Where(r => r.UserId == CurrentUserId)
                .OrderByDescending(r => r.StartDate)
                .ToListAsync();

            return View(new ReservationViewModel { Results = reservations });
        }

        public async Task<IActionResult> Details(int id)
        {
            var reservation = await _db.Reservations
                .Include(r => r.Listing)
                    .ThenInclude(l => l!.Airport)
                .FirstOrDefaultAsync(r => r.id == id);

            if (reservation == null) return NotFound();
            if (reservation.UserId != CurrentUserId) return Forbid();

            return View(reservation);
        }

        public async Task<IActionResult> Create(int listingId)
        {
            var listing = await _db.ParkingListings
                .Include(p => p.Airport)
                .FirstOrDefaultAsync(p => p.Id == listingId && p.IsActive);

            if (listing == null) return NotFound();

            ViewBag.Listing = listing;
            return View(new Reservation { ListingId = listingId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reservation reservation)
        {
            ModelState.Remove("UserId");
            ModelState.Remove("TotalPrice");
            ModelState.Remove("Status");
            ModelState.Remove("Listing");

            var listing = await _db.ParkingListings.FindAsync(reservation.ListingId);
            if (listing == null) return NotFound();

            if (reservation.EndDate <= reservation.StartDate)
                ModelState.AddModelError("EndDate", "End date must be after start date.");

            if (reservation.StartDate.Date < DateTime.Today)
                ModelState.AddModelError("StartDate", "Start date cannot be in the past.");

            if (ModelState.IsValid)
            {
                int days = (reservation.EndDate - reservation.StartDate).Days;
                reservation.UserId = CurrentUserId;
                reservation.TotalPrice = listing.PricePerDay * days;
                reservation.Status = true;

                _db.Reservations.Add(reservation);
                await _db.SaveChangesAsync();

                TempData["Success"] = "Reservation booked successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Listing = await _db.ParkingListings.Include(p => p.Airport).FirstOrDefaultAsync(p => p.Id == reservation.ListingId);
            return View(reservation);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var reservation = await _db.Reservations.Include(r => r.Listing).FirstOrDefaultAsync(r => r.id == id);
            if (reservation == null) return NotFound();
            if (reservation.UserId != CurrentUserId) return Forbid();

            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Reservation reservation)
        {
            if (id != reservation.id) return BadRequest();

            ModelState.Remove("UserId");
            ModelState.Remove("TotalPrice");
            ModelState.Remove("Status");
            ModelState.Remove("Listing");

            var existing = await _db.Reservations.Include(r => r.Listing).FirstOrDefaultAsync(r => r.id == id);
            if (existing == null) return NotFound();
            if (existing.UserId != CurrentUserId) return Forbid();

            if (reservation.EndDate <= reservation.StartDate)
                ModelState.AddModelError("EndDate", "End date must be after start date.");

            if (ModelState.IsValid)
            {
                var listing = await _db.ParkingListings.FindAsync(existing.ListingId);
                int days = (reservation.EndDate - reservation.StartDate).Days;

                existing.StartDate = reservation.StartDate;
                existing.EndDate = reservation.EndDate;
                existing.VehicleInfo = reservation.VehicleInfo;
                existing.TotalPrice = listing!.PricePerDay * days;

                try
                {
                    await _db.SaveChangesAsync();
                    TempData["Success"] = "Reservation updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _db.Reservations.AnyAsync(r => r.id == id)) return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(reservation);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var reservation = await _db.Reservations
                .Include(r => r.Listing)
                    .ThenInclude(l => l!.Airport)
                .FirstOrDefaultAsync(r => r.id == id);

            if (reservation == null) return NotFound();
            if (reservation.UserId != CurrentUserId) return Forbid();

            return View(reservation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _db.Reservations.FindAsync(id);
            if (reservation == null) return NotFound();
            if (reservation.UserId != CurrentUserId) return Forbid();

            _db.Reservations.Remove(reservation);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Reservation cancelled.";

            return RedirectToAction(nameof(Index));
        }
    }
}
