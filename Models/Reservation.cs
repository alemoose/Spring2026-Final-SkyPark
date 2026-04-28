using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Spring2026_Final_SkyPark.Models
{
    public class Reservation
    {
        public int id { get; set; }

        [Required]
        [MaxLength(450)]
        public string UserId { get; set; } = "";

        [Required]
        public int ListingId { get; set; }

        public ParkingListing? Listing { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal TotalPrice { get; set; }

        [Required]
        public bool Status { get; set; } = true;

        [Required]
        [StringLength(500)]
        [Display(Name = "Vehicle Info")]
        public string VehicleInfo { get; set; } = "";
    }
}
