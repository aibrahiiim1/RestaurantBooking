using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class Attachment
    {
        public int Id { get; set; }

        [MaxLength(300)]
        public string FileName { get; set; }

        [Url]
        [MaxLength(500)]
        public string Url { get; set; }
        public int RestaurantId { get; set; }

        // Navigation property
        public Restaurant Restaurant { get; set; }

    }
}
