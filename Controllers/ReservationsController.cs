using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spring2026_Final_SkyPark.Data;
using Spring2026_Final_SkyPark.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Spring2026_Final_SkyPark.Controllers
{
    //[Authorize]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ReservationsController(ApplicationDbContext db)
        {
            _db = db;
        }

        //users can only see their own reservations -- needs to be logged in to see dashboard

        public async Task<IActionResult> Details(int id)
        {

            var reservation = await _db.Reservations
                .Include(m => m.Listing)
                .FirstOrDefaultAsync(m => m.id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        public async Task<IActionResult> Index()
        {
            var reservations = await _db.Reservations
                .Include(m => m.Listing)
                .ToListAsync();
            var vm = new ReservationViewModel
            {
                Results = reservations
            };
            return View(vm);
        }

        //modify, cancel reservation
        public async Task<IActionResult> Edit(int id)
        {
            var reservations = await _db.Reservations.FindAsync(id);
            if (reservations == null)
            {
                return NotFound();
            }

            return View(reservations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Reservation reservation)
        {
            if (id != reservation.id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _db.Reservations.FindAsync(id);
                    if (existing == null)
                    {
                        return NotFound();
                    }

                    existing.StartDate = reservation.StartDate;
                    existing.EndDate = reservation.EndDate;
                    existing.VehicleInfo = reservation.VehicleInfo;

                    await _db.SaveChangesAsync();
                    TempData["Success"] = "Reservation updated successfully.";
                }

                catch (DbUpdateConcurrencyException)
                {
                    if (!await _db.Reservations.AnyAsync(p => p.id == id))
                    {
                        return NotFound();

                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(reservation);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var reservation = await _db.Reservations
                   .Include(m => m.Listing)
                   .FirstOrDefaultAsync(m => m.id == id);
            if (reservation == null)
            {
                return NotFound();
            }
            return View(reservation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _db.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _db.Reservations.Remove(reservation);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Reservation cancelled successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
