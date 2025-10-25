namespace RestaurantBooking.UI.Models
{
    public class OpeningTime
    {
        public int Id { get; set; }
        public DayOfWeek DayOfWeek { get; set; }  
        public TimeOnly OpenAt { get; set; }      
        public TimeOnly CloseAt { get; set; }     
        public bool IsClosed { get; set; }
        public int RestaurantId { get; set; }     

        // Navigation property
        public Restaurant Restaurant { get; set; }
    }
}
