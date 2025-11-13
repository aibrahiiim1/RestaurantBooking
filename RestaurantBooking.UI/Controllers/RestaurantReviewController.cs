using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class RestaurantReviewController : Controller
    {
        private readonly RestaurantBookingData _context;
        public RestaurantReviewController(RestaurantBookingData context)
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
            var model = await _context.RestaurantReviews.OrderByDescending(c => c.ReviewDate).ToListAsync();

            return View(model);
        }
    }
}
