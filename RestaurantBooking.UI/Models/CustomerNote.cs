using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class CustomerNote
    {
        // We may need to add date and time of the note
        public int Id { get; set; }
        public int CustomerId { get; set; }
        [MaxLength(80)]
        public string? Allergy { get; set; }
        [MaxLength(1000)]
        public string? Note { get; set; } = string.Empty;

        // Navigation property
        public Customer Customer { get; set; }
    }
}
