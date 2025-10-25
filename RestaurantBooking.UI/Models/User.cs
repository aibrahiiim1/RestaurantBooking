namespace RestaurantBooking.UI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int RestaurantId { get; set; }
        public int RoleId { get; set; }

        // Navigation property
        public Restaurant Restaurant { get; set; }
        public Role Role { get; set; }

    }
}
