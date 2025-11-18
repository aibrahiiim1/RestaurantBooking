using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class CustomerAllergy
    {
        // We may need to add date and time of the note
        public int Id { get; set; }
        public int ReservationId { get; set; }
        [MaxLength(80)]
        public string? Allergy { get; set; }
        [MaxLength(1000)]
        public string? OtherAllergies { get; set; }


    }
}
