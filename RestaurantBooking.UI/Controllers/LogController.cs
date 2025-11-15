using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;
using RestaurantBooking.UI.Models;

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
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Log model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Logs.FirstOrDefaultAsync(c => c.CreatedByUserId == model.CreatedByUserId);
            if (user == null)
            {
                ModelState.AddModelError("User", "User doesn't exist");
            }

            var restaurant = await _context.Logs.FirstOrDefaultAsync(c => c.RestaurantId == model.RestaurantId);
            if (restaurant == null)
            {
                ModelState.AddModelError("Restaurant", "Restaurant doesn't exist");
            }

            model.Message = model.Message?.ToLower().Trim();
            await _context.Logs.AddAsync(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Get");
        }
    }
}
