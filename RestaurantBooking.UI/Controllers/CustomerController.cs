using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class CustomerController : Controller
    {
        private readonly RestaurantBookingData _context;

        public CustomerController(RestaurantBookingData context )
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _context.Customers.OrderBy(c => c.FirstName).ToListAsync();

            return View(customers);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var customers = await _context.Customers.OrderBy(c => c.FirstName).ToListAsync();

            return View(customers);
        }
    }
}
