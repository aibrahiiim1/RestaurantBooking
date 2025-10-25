using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class CustomerNote
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string Allergy { get; set; }
        public string Note { get; set; } = string.Empty;

        // Navigation property
        public Customer Customer { get; set; }
    }
}
