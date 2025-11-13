using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class ReservationController : Controller
    {
        private RestaurantBookingData _context;
        public ReservationController(RestaurantBookingData context)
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
            var model = await _context.Reservations.OrderByDescending(c => c.StartTime).ToListAsync();
            return View(model);
        }
    }
}
