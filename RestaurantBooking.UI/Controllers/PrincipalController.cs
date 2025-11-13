using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class PrincipalController : Controller
    {
        private readonly RestaurantBookingData _context;
        public PrincipalController(RestaurantBookingData context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Get() {
            var model = await _context.Principals.OrderBy(c => c.Type).ToListAsync();
            return View(model);
        }
    }
}
