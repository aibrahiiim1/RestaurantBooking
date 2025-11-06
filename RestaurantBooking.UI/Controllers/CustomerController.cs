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

            customerInfo.PhoneNumber = (customerInfo.PhoneNumber ?? string.Empty).Trim();

            // May need a different logic
            customerInfo.IsActive = true;

            customerInfo.RoleId = 1;

            return customerInfo;
        }


        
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


        [HttpGet]
        public async Task<IActionResult> Update(int ID)
        {
            if(ID <= 0)
                return BadRequest();

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == ID);

            if (customer == null) 
                return NotFound();


            return View(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Update(Customer model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            if(model != null && model.Id > 0)
            {
                model = PrepareCustomerData(model);
                _context.Update(model);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Get");
        }




        [HttpGet]
        public async Task<IActionResult> Delete(int ID)
        {
            if (ID <= 0)
                return BadRequest();

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == ID);

            return customer == null ? NotFound() : View(customer);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int ID)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Id == ID);

            if (customer == null) NotFound(); 
            
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return RedirectToAction("Get");
        }
    }
}
