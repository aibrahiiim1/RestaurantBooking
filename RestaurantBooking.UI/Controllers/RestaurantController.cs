using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly RestaurantBookingData _context;

        public RestaurantController(RestaurantBookingData context)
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
            //cuisine is null ERROR
            var model = await _context.Restaurants.Include(x=>x.Cuisine).OrderBy(c => c.Id).ToListAsync();
            return View(model);
        }
    }
}
