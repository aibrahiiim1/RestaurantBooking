namespace RestaurantBooking.UI.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; }
        public int RoleId { get; set; }

        // Navigation property
        public Role Role { get; set; }

    }
}
