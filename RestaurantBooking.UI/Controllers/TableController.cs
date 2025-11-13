using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class TableController : Controller
    {
        private readonly RestaurantBookingData _context;
        public TableController(RestaurantBookingData context)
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
            var model = await _context.Tables.OrderBy(c => c.TableNumber).ToListAsync();

            return View(model);
        }
    }
}
