namespace RestaurantBooking.UI.Models
{
    public class Attachement
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string Url { get; set; }
        public int RestaurantId { get; set; }
    }
}
