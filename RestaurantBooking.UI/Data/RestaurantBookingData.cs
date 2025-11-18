using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Models;

namespace RestaurantBooking.UI.Data
{
    public class RestaurantBookingData : DbContext
    {
        public RestaurantBookingData(DbContextOptions<RestaurantBookingData> options) : base(options)
        {
        }

        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<Cuisine> Cuisines { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerAllergy> CustomerNotes { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<OpeningTime> OpenTimes { get; set; }
        public DbSet<Principal> Principals { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<ReservationType> ReservationTypes { get; set; }
        public DbSet<RestaurantReview> RestaurantReviews { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<SpecialEvent> SpecialEvents { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<User> Users { get; set; }
    }
}