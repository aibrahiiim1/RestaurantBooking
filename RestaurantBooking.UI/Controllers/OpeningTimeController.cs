using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class OpeningTimeController : Controller
    {
        private readonly RestaurantBookingData _context;
        public OpeningTimeController(RestaurantBookingData c) 
        {
            _context = c;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var model = await _context.OpenTimes.OrderBy(c => c.Restaurant.Name).ToListAsync();
            return View(model);
        }
    }
}
