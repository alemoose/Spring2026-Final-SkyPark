using System.ComponentModel.DataAnnotations;

namespace Spring2026_Final_SkyPark.Models
{
    public class Airport
    {
        public int Id { get; set; }

        [Required, StringLength(3)]
        [Display(Name = "IATA Code")]
        public string IataCode { get; set; } = "";

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, StringLength(100)]
        public string City { get; set; } = "";

        [Required, StringLength(50)]
        public string State { get; set; } = "";

        public ICollection<ParkingListing> ParkingListings { get; set; } = new List<ParkingListing>();
    }
}
