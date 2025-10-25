namespace RestaurantBooking.UI.Models
{
    public class SpecialEvent
    {
        public int Id { get; set; }
        public string EventName { get; set; }
        public string Description { get; set; }
        public DateTime EventStartDate { get; set; }
        public DateTime EventEndDate { get; set; }
        public int RestaurantId { get; set; }

        // Navigation property
        public Restaurant Restaurant { get; set; }
    }
}
