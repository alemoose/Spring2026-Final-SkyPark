using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Spring2026_Final_SkyPark.Models;

namespace Spring2026_Final_SkyPark.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Airport> Airports { get; set; }
        public DbSet<ParkingListing> ParkingListings { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
    }
}
