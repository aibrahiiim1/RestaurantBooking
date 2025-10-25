using RestaurantBooking.UI.Models.Enum;

namespace RestaurantBooking.UI.Models
{
    public class Principal
    {
        public int Id { get; set; }
        public PrincipalType Type { get; set; }   // e.g. Customer, User, System
        public int? CustomerId { get; set; }      // link if this principal is a customer
        public int? UserId { get; set; }          // link if this principal is an admin/staff user

        // Navigation properties
        public Customer? Customer { get; set; }
        public User? User { get; set; }
    }
}
