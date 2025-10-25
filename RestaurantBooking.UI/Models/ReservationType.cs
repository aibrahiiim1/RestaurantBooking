using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class ReservationType
    {
        public int Id { get; set; }
        [MaxLength(40)]
        public string Type { get; set; }
    }
}
