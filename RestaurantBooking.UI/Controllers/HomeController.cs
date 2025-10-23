using Microsoft.AspNetCore.Mvc;

namespace RestaurantBooking.UI.Controllers
{
    public class HomeController : Controller
    {



        public IActionResult Index()
        {
            return View();
        }

    }
}
