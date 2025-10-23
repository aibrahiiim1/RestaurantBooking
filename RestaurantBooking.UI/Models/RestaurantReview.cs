namespace RestaurantBooking.UI.Models
{
    public class RestaurantReview
    {
      public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Rating { get; set; } // e.g., 1 to 5
        public int ReviewById { get; set; }
        public DateTime ReviewDate { get; set; }
        public int RestaurantId { get; set; }

    }
}
