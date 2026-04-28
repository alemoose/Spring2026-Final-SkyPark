using Humanizer;
using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Spring2026_Final_SkyPark.Models
{
    public class Reservation
    {
        public int id { get; set; }
        public int UserId { get; set; }
        public int ListingId { get; set; }
        public ParkingListing? Listing { get; set; } = null!;

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
    
        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public double TotalPrice { get; set; }

        [Required]
        public bool Status { get; set; }

        [Required]
        [Display(Name = "Vehicle Information")]
        public string VehicleInfo { get; set; } = "";

        


    }
}
