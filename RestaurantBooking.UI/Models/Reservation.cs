using RestaurantBooking.UI.Models.Enum;

namespace RestaurantBooking.UI.Models
{
    public class Reservation
    {  
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int NumberOfGuests { get; set; }
        public Status StatusId { get; set; }
        public int ReservationTypeId { get; set; }
        public int PromotionsId { get; set; }
        public int CustomerNoteId { get; set; }
        public DateTime CreatedTime { get; set; }
        public int CreatedByPrincipalId { get; set; }
        public DateTime UpdatedTime { get; set; }
        public int TableId { get; set; }    // Unique identifier for each table

        // Navigation properties
        public Customer Customer { get; set; }
        public ReservationType ReservationType  { get; set; }
        public Promotion Promotion  { get; set; }
        public CustomerNote CustomerNote { get; set; }
        public Principal CreatedByPrincipal { get; set; }
        public Table Table { get; set; }

    }
}
