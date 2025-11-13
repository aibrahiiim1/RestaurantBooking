using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class RoleController : Controller
    {
        private readonly RestaurantBookingData _context;
        public RoleController(RestaurantBookingData context) 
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
            var model = await _context.Roles.OrderBy(c => c.Id).ToListAsync();

            return View(model);
        }
    }
}
