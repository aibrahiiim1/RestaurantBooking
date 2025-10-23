using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.UI.Models.Enum
{
    public enum PrincipalType
    {
        [Display(Name="Created By Customer")]
        Customer = 1,
        [Display(Name = "Created By User Admin")]
        User = 2,
        System = 3
    }
}
