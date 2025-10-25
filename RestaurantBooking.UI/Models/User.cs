using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class User
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Username { get; set; }
        [MaxLength(200)]
        public string PasswordHash { get; set; }
        [MaxLength(254)]
        public string Email { get; set; }
        [MaxLength(160)]
        public string FullName { get; set; } = string.Empty;
        public int RestaurantId { get; set; }
        public int RoleId { get; set; }

        // Navigation property
        public Restaurant Restaurant { get; set; }
        public Role Role { get; set; }

    }
}
