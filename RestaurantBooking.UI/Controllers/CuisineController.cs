using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;
using RestaurantBooking.UI.Models;
using RestaurantBooking.UI.Models.DTO;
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
        public async Task<IActionResult> Create(CuisineAddDto Dto)
        {

            // ModelState.Remove("Id");        to ignore Id validation

            if (!ModelState.IsValid)
                return View(Dto);


            if (await _context.Cuisines.AnyAsync(c => c.Name.ToLower() == (Dto.Name ?? string.Empty).Trim().ToLower()))
            {
                ModelState.AddModelError("Name", "This cuisine already exists");
                return View(Dto);
            }

            var trimmedName = Dto.Name.Trim();

            Dto.Name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(trimmedName.ToLower());
            
            var DtoModel=new Cuisine
            {
                Name = Dto.Name
            };
            _context.Cuisines.Add(DtoModel);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Get));
        }
    }
}
