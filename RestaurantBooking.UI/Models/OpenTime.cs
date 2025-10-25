namespace RestaurantBooking.UI.Models
{
    public class OpenTime
    {
        public int Id { get; set; }
        public DayOfWeek DayOfWeek { get; set; }  // Day of the week (e.g., Monday, Tuesday)
        public TimeOnly OpenAt { get; set; }      // Opening time
        public TimeOnly CloseAt { get; set; }     // Closing time
        public DateTime BlackoutDate { get; set; } // Specific date when the restaurant is closed
        public int RestaurantId { get; set; }     // Foreign key to the Restaurant

        // Navigation property
        public Restaurant Restaurant { get; set; }
    }
}
