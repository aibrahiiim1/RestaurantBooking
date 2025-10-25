namespace RestaurantBooking.UI.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public int CuisineId { get; set; } // Total number of seats available


        // Navigation property

        public Cuisine Cuisine { get; set; }
    }
}
