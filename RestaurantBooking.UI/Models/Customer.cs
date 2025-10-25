using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [MaxLength(40)]
        public string FirstName { get; set; }
        [MaxLength(50)]
        public string LastName { get; set; }

        [MaxLength(254)]
        public string Email { get; set; }

        [Phone]
        [MaxLength(30)]
        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; }
        public int RoleId { get; set; }

        // Navigation property
        public Role Role { get; set; }

        public ICollection<Reservation> Reservations { get; set; }


    }
}
