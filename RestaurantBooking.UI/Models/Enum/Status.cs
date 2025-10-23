using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models.Enum
{
    public enum Status
    {
        Confirmed = 1,
        Canceled = 2,
        NoShow = 3,
        Completed = 4,
        Pending = 5
    }
}
