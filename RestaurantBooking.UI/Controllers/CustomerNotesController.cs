using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;
using RestaurantBooking.UI.Models;

namespace RestaurantBooking.UI.Controllers
{
    public class CustomerNotesController : Controller
    {
        private readonly RestaurantBookingData _context;

        public IActionResult Index()
        {
            return View();
        }

        public CustomerNotesController(RestaurantBookingData context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var notes = await _context.CustomerNotes.OrderBy(c => c.Customer).ToListAsync();

            return View(notes);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task <IActionResult> Create(CustomerNote model)
        {
            model.Allergy = model.Allergy?.Trim();
            model.Note = model.Note?.Trim();

            //if (!ModelState.IsValid) 
            //    return View(model);


            if(! await _context.Customers.AnyAsync(c => c.Email == model.Customer.Email))
            {
                ModelState.AddModelError("Error", "Customer with this email does not exist.");
                return View(model);
            }

            //Customer property is not null in the model
            model.Customer = null;

            _context.CustomerNotes.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Get");
        }


    }
}
