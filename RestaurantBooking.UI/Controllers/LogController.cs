using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class LogController : Controller
    {


        private readonly RestaurantBookingData _context;
        public LogController(RestaurantBookingData context) 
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
            var model = await _context.Logs.OrderByDescending(c => c.CreatedTime).ToListAsync();
            
            return View(model);
        }
    }
}
