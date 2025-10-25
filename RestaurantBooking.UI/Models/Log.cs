using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class Log
    {
        public int Id { get; set; }
        public DateTime CreatedTime { get; set; }

        [MaxLength(120)]
        public string OperationName { get; set; }        // Log level (e.g., Info, Warning, Error)
        public int RestaurantId { get; set; }      
        public int CreatedByUserId { get; set; }    
        [MaxLength(2000)]
        public string? Message { get; set; }

        // Navigation properties
        public Restaurant Restaurant { get; set; }
        public User CreatedByUser { get; set; }
    }
}
