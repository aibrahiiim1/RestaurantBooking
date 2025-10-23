namespace RestaurantBooking.UI.Models
{
    public class Reservation
    {  
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int NumberOfGuests { get; set; }
        public int StatusId { get; set; }
        public int BookingTypeId { get; set; }
        public int PromotionsId { get; set; }
        public int CustomerNoteId { get; set; }
        public DateTime CreatedTime { get; set; }
        public int CreatedByPrincipalId { get; set; }
        public DateTime UpdatedTime { get; set; }
        public int TableId { get; set; }    // Unique identifier for each table

    }
}
