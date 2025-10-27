using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models.DTO
{
    public class CuisineAddDto
    {
        [MaxLength(100)]
        public string Name { get; set; }
    }
}
