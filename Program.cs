using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Spring2026_Final_SkyPark.Data;
using Spring2026_Final_SkyPark.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await Spring2026_Final_SkyPark.Data.DbInitializer.SeedRolesAndAdminAsync(scope.ServiceProvider);
    
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    db.Database.Migrate();
    
    if (!db.Reservations.Any())
    {
        db.Reservations.AddRange(
            new Reservation
            {
                UserId = "seed-user-1",
                ListingId = 1,
                StartDate = DateTime.Now.AddDays(-5),
                EndDate = DateTime.Now.AddDays(-3),
                TotalPrice = 60,
                Status = true
            },
            new Reservation
            {
                UserId = "seed-user-1",
                ListingId = 2,
                StartDate = DateTime.Now.AddDays(-2),
                EndDate = DateTime.Now.AddDays(-1),
                TotalPrice = 40,
                Status = true
            },
            new Reservation
            {
                UserId = "seed-user-1",
                ListingId = 3,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(2),
                TotalPrice = 75,
                Status = true
            }
        );

        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();