namespace RestaurantBooking.UI.Models
{
    public class Table
    {
        public int Id { get; set; }    // Unique identifier for each table
        public int TableNumber { get; set; }  // Table number in the restaurant
        public int SeatingCapacity { get; set; }  // Maximum number of guests that can be seated at the table
        public bool isAvailable { get; set; }
        public int RestaurantId { get; set; }


        // Navigation property
        public Restaurant Restaurant { get; set; }
    }
}
