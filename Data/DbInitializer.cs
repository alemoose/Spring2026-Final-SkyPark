using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Spring2026_Final_SkyPark.Models;

namespace Spring2026_Final_SkyPark.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            const string adminEmail = "admin@skypark.local";
            const string adminPassword = "Admin123!";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (!result.Succeeded)
                {
                    throw new Exception("Failed to create admin user: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            var db = serviceProvider.GetRequiredService<ApplicationDbContext>();
            await SeedAirportsAndListingsAsync(db);
        }

        private static async Task SeedAirportsAndListingsAsync(ApplicationDbContext db)
        {
            if (await db.Airports.AnyAsync()) return;

            var airports = new List<Airport>
            {
                new() { IataCode = "BHM", Name = "Birmingham-Shuttlesworth International", City = "Birmingham", State = "AL" },
                new() { IataCode = "ATL", Name = "Hartsfield-Jackson Atlanta International", City = "Atlanta", State = "GA" },
                new() { IataCode = "BNA", Name = "Nashville International", City = "Nashville", State = "TN" },
                new() { IataCode = "MSY", Name = "Louis Armstrong New Orleans International", City = "New Orleans", State = "LA" },
                new() { IataCode = "MEM", Name = "Memphis International", City = "Memphis", State = "TN" },
                new() { IataCode = "HSV", Name = "Huntsville International", City = "Huntsville", State = "AL" },
            };

            db.Airports.AddRange(airports);
            await db.SaveChangesAsync();

            var bhm = airports[0]; var atl = airports[1]; var bna = airports[2];
            var msy = airports[3]; var mem = airports[4]; var hsv = airports[5];

            var listings = new List<ParkingListing>
            {
                // BHM listings
                new()
                {
                    Title = "BHM Airport Economy Lot A",
                    Description = "Spacious open-air lot just a 5-minute shuttle ride from the terminal. 24/7 security cameras and on-site staff.",
                    Address = "5900 Messer Airport Hwy, Birmingham, AL 35212",
                    PricePerDay = 9.00m,
                    MaxVehicles = 120,
                    IsCovered = false,
                    Latitude = 33.5631, Longitude = -86.7534,
                    AirportId = bhm.Id,
                    AvailableFrom = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new()
                {
                    Title = "BHM Covered Parking Garage",
                    Description = "Multi-level covered parking garage directly connected to the terminal via walkway. EV charging available on level 2.",
                    Address = "5900 Messer Airport Hwy Garage, Birmingham, AL 35212",
                    PricePerDay = 18.00m,
                    MaxVehicles = 60,
                    IsCovered = true,
                    Latitude = 33.5645, Longitude = -86.7521,
                    AirportId = bhm.Id,
                    AvailableFrom = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new()
                {
                    Title = "BHM Premium Valet",
                    Description = "Drop off at departures, pick up at arrivals. Covered, secured, and detailed while you fly.",
                    Address = "5800 Airport Hwy, Birmingham, AL 35212",
                    PricePerDay = 25.00m,
                    MaxVehicles = 20,
                    IsCovered = true,
                    Latitude = 33.5620, Longitude = -86.7545,
                    AirportId = bhm.Id,
                    AvailableFrom = new DateTime(2025, 3, 1),
                    IsActive = true
                },

                // ATL listings
                new()
                {
                    Title = "ATL Express Park – North",
                    Description = "Shuttle runs every 10 minutes to the North terminal. Great for Delta flyers. Open 24 hours.",
                    Address = "2000 Airport Connector, College Park, GA 30337",
                    PricePerDay = 12.00m,
                    MaxVehicles = 200,
                    IsCovered = false,
                    Latitude = 33.6493, Longitude = -84.4412,
                    AirportId = atl.Id,
                    AvailableFrom = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new()
                {
                    Title = "ATL Covered Economy Garage",
                    Description = "7-story covered garage with direct skywalk access to both terminals. Reserved spots available.",
                    Address = "2100 Economy Dr, College Park, GA 30337",
                    PricePerDay = 16.00m,
                    MaxVehicles = 350,
                    IsCovered = true,
                    Latitude = 33.6510, Longitude = -84.4398,
                    AirportId = atl.Id,
                    AvailableFrom = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new()
                {
                    Title = "ATL Park-N-Fly South Lot",
                    Description = "Affordable uncovered lot south of the airport. Free shuttle, luggage assistance, and complimentary car wash with 5+ night stay.",
                    Address = "3200 Camp Creek Pkwy, East Point, GA 30344",
                    PricePerDay = 8.50m,
                    MaxVehicles = 280,
                    IsCovered = false,
                    Latitude = 33.6478, Longitude = -84.4452,
                    AirportId = atl.Id,
                    AvailableFrom = new DateTime(2025, 2, 1),
                    IsActive = true
                },

                // BNA listings
                new()
                {
                    Title = "BNA Music Row Lot",
                    Description = "Close to the BNA terminal with a fun Nashville vibe. Uncovered but well-lit and monitored.",
                    Address = "1 Terminal Dr, Nashville, TN 37214",
                    PricePerDay = 10.00m,
                    MaxVehicles = 90,
                    IsCovered = false,
                    Latitude = 36.1269, Longitude = -86.6776,
                    AirportId = bna.Id,
                    AvailableFrom = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new()
                {
                    Title = "BNA SkyGarage – Level 3 Reserved",
                    Description = "Covered reserved level in the SkyGarage. Pre-book for guaranteed spot, walk to the terminal in under 3 minutes.",
                    Address = "1 Terminal Dr Garage, Nashville, TN 37214",
                    PricePerDay = 22.00m,
                    MaxVehicles = 45,
                    IsCovered = true,
                    Latitude = 36.1280, Longitude = -86.6760,
                    AirportId = bna.Id,
                    AvailableFrom = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new()
                {
                    Title = "BNA Economy Lot E",
                    Description = "Budget-friendly lot with shuttle service running every 15 minutes. Perfect for week-long business trips.",
                    Address = "500 Donelson Pike, Nashville, TN 37214",
                    PricePerDay = 7.00m,
                    MaxVehicles = 150,
                    IsCovered = false,
                    Latitude = 36.1255, Longitude = -86.6810,
                    AirportId = bna.Id,
                    AvailableFrom = new DateTime(2025, 4, 1),
                    IsActive = true
                },

                // MSY listings
                new()
                {
                    Title = "MSY Terminal Covered Garage",
                    Description = "Attached covered garage at the new MSY terminal. Walk to check-in in 2 minutes.",
                    Address = "900 Airline Dr, Kenner, LA 70062",
                    PricePerDay = 20.00m,
                    MaxVehicles = 80,
                    IsCovered = true,
                    Latitude = 29.9933, Longitude = -90.2580,
                    AirportId = msy.Id,
                    AvailableFrom = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new()
                {
                    Title = "MSY Budget Lot – Airline Dr",
                    Description = "Affordable open-air lot near MSY. Shuttle every 10 minutes, covered drop-off zone.",
                    Address = "800 Airline Dr, Kenner, LA 70062",
                    PricePerDay = 9.50m,
                    MaxVehicles = 100,
                    IsCovered = false,
                    Latitude = 29.9920, Longitude = -90.2595,
                    AirportId = msy.Id,
                    AvailableFrom = new DateTime(2025, 2, 1),
                    IsActive = true
                },

                // MEM listings
                new()
                {
                    Title = "MEM Blue Lot – Economy Parking",
                    Description = "Ground-level economy lot with a 10-minute shuttle. Best value near MEM.",
                    Address = "2491 Winchester Rd, Memphis, TN 38116",
                    PricePerDay = 8.00m,
                    MaxVehicles = 175,
                    IsCovered = false,
                    Latitude = 35.0434, Longitude = -89.9780,
                    AirportId = mem.Id,
                    AvailableFrom = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new()
                {
                    Title = "MEM Terminal Garage",
                    Description = "Covered multi-level garage connected to the ticket lobby. Elevator access, luggage carts on every floor.",
                    Address = "2491 Winchester Rd Garage, Memphis, TN 38116",
                    PricePerDay = 15.00m,
                    MaxVehicles = 110,
                    IsCovered = true,
                    Latitude = 35.0445, Longitude = -89.9764,
                    AirportId = mem.Id,
                    AvailableFrom = new DateTime(2025, 1, 1),
                    IsActive = true
                },

                // HSV listings
                new()
                {
                    Title = "HSV Rocket City Lot",
                    Description = "No-frills economy lot for Huntsville travelers. Shuttle runs on demand 24/7.",
                    Address = "1000 Glenn Hearn Blvd, Huntsville, AL 35824",
                    PricePerDay = 7.50m,
                    MaxVehicles = 60,
                    IsCovered = false,
                    Latitude = 34.6436, Longitude = -86.7750,
                    AirportId = hsv.Id,
                    AvailableFrom = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new()
                {
                    Title = "HSV Covered Premium Garage",
                    Description = "Brand-new covered garage at HSV with reserved spots. Walking distance to the terminal.",
                    Address = "1000 Glenn Hearn Blvd Garage, Huntsville, AL 35824",
                    PricePerDay = 14.00m,
                    MaxVehicles = 35,
                    IsCovered = true,
                    Latitude = 34.6448, Longitude = -86.7740,
                    AirportId = hsv.Id,
                    AvailableFrom = new DateTime(2025, 6, 1),
                    IsActive = true
                },
            };

            db.ParkingListings.AddRange(listings);
            await db.SaveChangesAsync();
        }
    }
}
