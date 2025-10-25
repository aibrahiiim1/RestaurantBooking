using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class RestaurantReview
    {
        public int Id { get; set; }
        [MaxLength(120)]
        public string Title { get; set; }
        [MaxLength(2000)]
        public string? Description { get; set; }
        [Range(1, 5)]
        public int Rating { get; set; } // e.g., 1 to 5
        public DateTime ReviewDate { get; set; }
        public int RestaurantId { get; set; }
        public int CustomerId { get; set; }


        // Navigation properties

        public Restaurant Restaurant { get; set; }
        public Customer Customer { get; set; }
    }
}
