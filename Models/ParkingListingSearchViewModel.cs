using System.ComponentModel.DataAnnotations;

namespace Spring2026_Final_SkyPark.Models
{
    public class ParkingListingSearchViewModel
    {
        public List<ParkingListing> Results { get; set; } = new();
        public List<Airport> Airports { get; set; } = new();

        [Display(Name = "Airport")]
        public int? AirportId { get; set; }

        [Display(Name = "Min Price/Day")]
        public decimal? MinPrice { get; set; }

        [Display(Name = "Max Price/Day")]
        public decimal? MaxPrice { get; set; }

        [Display(Name = "Covered Only")]
        public bool? IsCovered { get; set; }

        [Display(Name = "Search")]
        public string? SearchTerm { get; set; }
    }
}
