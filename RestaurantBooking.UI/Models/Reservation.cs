using RestaurantBooking.UI.Models.Enum;
using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class Reservation
    {  
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        [Range(1, 1000)]
        public int NumberOfGuests { get; set; }
        [MaxLength(100)]
        public string? CancelReason { get; set; }
        public Status StatusId { get; set; }
        public int ReservationTypeId { get; set; }
        public int? PromotionsId { get; set; }
        [MaxLength(200)]
        public string ReservationNote { get; set; }

        public DateTime CreatedTime { get; set; }
        public int CreatedByPrincipalId { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public int TableId { get; set; }    // Unique identifier for each table

        // Navigation properties
        public Customer Customer { get; set; }
        public ReservationType ReservationType  { get; set; }
        public Promotion? Promotion  { get; set; }
        public Principal CreatedByPrincipal { get; set; }
        public Table Table { get; set; }

    }
}
