using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class PromotionController : Controller
    {
        private readonly RestaurantBookingData _context;
        public PromotionController(RestaurantBookingData context)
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
            var model = await _context.Promotions.OrderByDescending(c => c.StartDate).ToListAsync();
            return View(model);
        }
    }
}
