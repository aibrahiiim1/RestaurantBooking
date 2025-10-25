using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models
{
    public class Restaurant
    {
        public int Id { get; set; }

        [MaxLength(120)]
        public string Name { get; set; }

        [MaxLength(60)]
        public string AddressLine1 { get; set; }
        [MaxLength(60)]
        public string? AddressLine2 { get; set; }

        [MaxLength(168)]
        public string City { get; set; }

        [MaxLength(15)]
        public string? PostalCode { get; set; }

        [MaxLength(60)]
        public string Country { get; set; }

        [Phone]
        [MaxLength(30)]
        public string PhoneNumber { get; set; } // Add UQ constraint

        [MaxLength(254)]
        public string Email { get; set; } // Add UQ constraint


        public int CuisineId { get; set; }


        // Navigation property
        public Cuisine Cuisine { get; set; }

        public ICollection<Table> Tables {get; set;}
        public ICollection<OpeningTime> OpeningTimes { get; set; }
        public ICollection<Attachment> Attachments { get; set; }


    }
}
