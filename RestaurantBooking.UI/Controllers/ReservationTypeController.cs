using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class ReservationTypeController : Controller
    {
        private readonly RestaurantBookingData _context;
        public ReservationTypeController(RestaurantBookingData context)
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
            var model = await _context.ReservationTypes.OrderBy(c => c.Id).ToListAsync();

            return View(model);
        }
    }
}
