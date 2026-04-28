using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spring2026_Final_SkyPark.Data;
using Spring2026_Final_SkyPark.Models;

namespace Spring2026_Final_SkyPark.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _db;

        public AdminController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext db)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _db = db;
        }
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            var list = new List<UserRoleListItem>();
            foreach (var user in users)
            {
                list.Add(new UserRoleListItem
                {
                    Id = user.Id,
                    UserName = user.UserName ?? "",
                    Email = user.Email ?? "",
                    Roles = await _userManager.GetRolesAsync(user)
                });
            }
            return View(list);
        }
        public async Task<IActionResult> EditRoles(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var allRoles = await _roleManager.Roles.ToListAsync();
            var userRoles = await _userManager.GetRolesAsync(user);

            var vm = new EditUserRolesViewModel
            {
                UserId = user.Id,
                UserName = user.UserName ?? "",
                Email = user.Email ?? "",
                Roles = allRoles.Select(r => new RoleSelection
                {
                    RoleName = r.Name ?? "",
                    Selected = userRoles.Contains(r.Name ?? "")
                }).ToList()
            };

            return View(vm);
        }

        public async Task<IActionResult> Reports()
        {
            var revenueByAirport = await _db.Reservations
                .Include(r => r.Listing)
                .ThenInclude(l => l!.Airport)
                .Where(r => r.Listing != null && r.Listing.Airport != null)
                .GroupBy(r => r.Listing!.Airport!.Name)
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRoles(EditUserRolesViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null) return NotFound();

            // Prevent admin from removing their own Admin role (lockout protection)
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser?.Id == user.Id)
            {
                var stillAdmin = model.Roles.Any(r => r.RoleName == "Admin" && r.Selected);
                if (!stillAdmin)
                {
                    TempData["Error"] = "You cannot remove your own Admin role.";
                    return RedirectToAction(nameof(EditRoles), new { id = model.UserId });
                }
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            var selectedRoles = model.Roles.Where(r => r.Selected).Select(r => r.RoleName).ToList();

            var toRemove = currentRoles.Except(selectedRoles).ToList();
            var toAdd = selectedRoles.Except(currentRoles).ToList();

            if (toRemove.Any())
                await _userManager.RemoveFromRolesAsync(user, toRemove);
            if (toAdd.Any())
                await _userManager.AddToRolesAsync(user, toAdd);

            TempData["Success"] = $"Roles updated for {user.UserName}.";
            return RedirectToAction(nameof(Users));
        }
    }
}