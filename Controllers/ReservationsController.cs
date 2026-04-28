using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spring2026_Final_SkyPark.Data;
using Spring2026_Final_SkyPark.Models;
using Microsoft.AspNetCore.Authorization;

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
                .FirstOrDefaultAsync(m => m.id == id);
            
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        public async Task<IActionResult> Index()
        {
            var reservations = await _db.Reservations.ToListAsync();
            var vm = new ReservationViewModel
            {
                Results = reservations
            };
            return View(vm);
        }

        //modify, cancel reservation
    }
}
