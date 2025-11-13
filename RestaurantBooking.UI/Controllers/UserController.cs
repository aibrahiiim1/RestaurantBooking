using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class UserController : Controller
    {
        private readonly RestaurantBookingData _context;
        public UserController(RestaurantBookingData context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var model = await _context.Users.OrderByDescending(c => c.Id).ToListAsync();

            return View(model);
        }
    }
}
