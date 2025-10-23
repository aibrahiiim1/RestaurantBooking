namespace RestaurantBooking.UI.Models
{
    public class Log
    {
        public int Id { get; set; }
        public DateTime CreatedTine { get; set; }  // Date and time of the log entry
        public string OperationName { get; set; }        // Log level (e.g., Info, Warning, Error)
        public int RestaurantId { get; set; }      // Log message
        public int CreatedById { get; set; }    // Optional exception details
    }
}
