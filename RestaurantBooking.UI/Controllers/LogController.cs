using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;

namespace RestaurantBooking.UI.Controllers
{
    public class LogController : Controller
    {


        private readonly RestaurantBookingData _Context;
        public LogController(RestaurantBookingData Context) 
        {
            _Context = Context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Get() 
        {
            var model = await _Context.Logs.OrderBy(c => c.CreatedTime).ToListAsync();
            
            return View(model);
        }
    }
}
