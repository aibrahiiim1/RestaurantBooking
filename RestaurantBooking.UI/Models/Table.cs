namespace RestaurantBooking.UI.Models
{
    public class Table
    {
        public int Id { get; set; }    
        public int TableNumber { get; set; }  
        public int SeatingCapacity { get; set; }  // Consider adding a range
        public bool IsAvailable { get; set; }
        public int RestaurantId { get; set; }


        // Navigation property
        public Restaurant Restaurant { get; set; }
    }
}
