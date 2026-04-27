using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Spring2026_Final_SkyPark.Models
{
    public class ParkingListing
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = "";

        [StringLength(1000)]
        public string Description { get; set; } = "";

        [Required, StringLength(200)]
        public string Address { get; set; } = "";

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        [Display(Name = "Price Per Day")]
        [Range(0.01, 9999.99)]
        public decimal PricePerDay { get; set; }

        [Required]
        [Display(Name = "Max Vehicles")]
        [Range(1, 500)]
        public int MaxVehicles { get; set; }

        [Display(Name = "Covered Parking")]
        public bool IsCovered { get; set; }

        [Required]
        [Range(-90.0, 90.0)]
        public double Latitude { get; set; }

        [Required]
        [Range(-180.0, 180.0)]
        public double Longitude { get; set; }

        [Required]
        [Display(Name = "Airport")]
        public int AirportId { get; set; }

        public Airport Airport { get; set; } = null!;

        [Required]
        [Display(Name = "Available From")]
        [DataType(DataType.Date)]
        public DateTime AvailableFrom { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
