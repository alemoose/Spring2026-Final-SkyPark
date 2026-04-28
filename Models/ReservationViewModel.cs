using System.ComponentModel.DataAnnotations;

namespace Spring2026_Final_SkyPark.Models
{
    public class ReservationViewModel
    {
        public List<Reservation> Results { get; set; } = new();
        public List<ParkingListing> Listing { get; set; } = new();
        public int? ListingId { get; set; }
        public double? TotalPrice { get; set; }

        [Display(Name = "Search")]
        public string? SearchTerm { get; set; }
    }
}
