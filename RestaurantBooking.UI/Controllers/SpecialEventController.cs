using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class SpecialEventController : Controller
    {
        private readonly RestaurantBookingData _context;
        public SpecialEventController(RestaurantBookingData context)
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
            var model = await _context.SpecialEvents.OrderByDescending(c=> c.EventStartDate).ToListAsync();
            return View(model); 
        }
    }
}
