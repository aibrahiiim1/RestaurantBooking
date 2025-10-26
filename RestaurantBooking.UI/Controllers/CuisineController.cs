using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;
using RestaurantBooking.UI.Models;
using System.Globalization;
using System.Threading.Tasks;

namespace RestaurantBooking.UI.Controllers
{
    public class CuisineController : Controller
    {
        private readonly RestaurantBookingData _context;

        public CuisineController(RestaurantBookingData context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var cuisines = await _context.Cuisines.OrderBy(c => c.Name).ToListAsync();

            return View(cuisines);
        }


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var cuisines = await _context.Cuisines.ToListAsync();

            return View(cuisines);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Cuisine model)
        {

            if (!ModelState.IsValid)
                return View(model);


            if (await _context.Cuisines.AnyAsync(c => c.Name.ToLower() == (model.Name ?? string.Empty).Trim().ToLower()))
            {
                ModelState.AddModelError("Name", "This cuisine already exists");
                return View(model);
            }

            var trimmedName = model.Name.Trim();

            model.Name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(trimmedName.ToLower());
            

            _context.Cuisines.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
