using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;
using RestaurantBooking.UI.Models;
using System.Globalization;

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

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        protected Customer PrepareCustomerData(Customer customerInfo)
        {
            customerInfo.FirstName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase((customerInfo.FirstName ?? string.Empty).Trim().ToLower());
      
            customerInfo.LastName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase((customerInfo.LastName ?? string.Empty).Trim().ToLower());
        
            customerInfo.Email = (customerInfo.Email ?? string.Empty).Trim().ToLower();

            customerInfo.IsActive = true;
            customerInfo.RoleId = 1;

            return customerInfo;
        }


        // Error - ModelState.IsValid is returning true
        [HttpPost]
        public async Task<IActionResult> Create(Customer model)
        {
            //ModelState.Remove("Id");
            if (!ModelState.IsValid)
            {
                return View(model);
            }
                

            if(await _context.Customers.AnyAsync(c => c.Email.ToLower() == (model.Email ?? string.Empty).ToLower().Trim()))
            {
                ModelState.AddModelError("Email", "This email already exists");
                return View(model);
            }

            model = PrepareCustomerData(model);

            await _context.AddAsync(model);
            await _context.SaveChangesAsync();


            return RedirectToAction("Get");
        }
    }
}
