namespace RestaurantBooking.UI.Models
{
    public class Attachment
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string Url { get; set; }
        public int RestaurantId { get; set; }

        // Navigation property
        public Restaurant Restaurant { get; set; }

    }
}
