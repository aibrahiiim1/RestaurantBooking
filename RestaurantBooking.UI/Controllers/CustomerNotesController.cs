using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;
using RestaurantBooking.UI.Models;
using System.Globalization;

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
            var notes = await _context.CustomerNotes.Include(cn => cn.Customer).OrderBy(c => c.Customer.FirstName).ToListAsync();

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

            //if (!ModelState.IsValid)
            //    return View(model);

            string customerEmail = (model.Customer?.Email ?? string.Empty).Trim().ToLower();

            if(string.IsNullOrEmpty(customerEmail))
            {
                ModelState.AddModelError("Customer.Email", "Customer email is required.");
                return View(model);
            }


            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email.ToLower() == customerEmail);

            if (customer == null)
            {
                ModelState.AddModelError("Customer.Email", "Customer with this email does not exist.");
                return View(model);
            }

            model.CustomerId = customer.Id;

            model.Customer = null;

            model.Allergy = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(model.Allergy ?? string.Empty).Trim();
            model.Note = model.Note?.Trim();

            _context.CustomerNotes.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Get");
        }


    }
}
