using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models.DTO
{
    public class CustomerNotesAddDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        [MaxLength(80)]
        public string? Allergy { get; set; }
        [MaxLength(1000)]
        public string? Note { get; set; } = string.Empty;

    }
}
