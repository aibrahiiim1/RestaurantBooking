using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantBooking.UI.Models
{
    public class RestaurantClosure
    {
        public int Id { get; set; }

        [Required]
        public int RestaurantId { get; set; }

        [Required]
        public DateTime ClosureDate { get; set; } 

        [MaxLength(100)]
        public string? Reason { get; set; } 

        public Restaurant Restaurant { get; set; } = null!;
    }
}
