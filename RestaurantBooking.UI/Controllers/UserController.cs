using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;
using RestaurantBooking.UI.Models;
using System.Globalization;

namespace RestaurantBooking.UI.Controllers
{
    public class UserController : Controller
    {
        private readonly RestaurantBookingData _context;
        public UserController(RestaurantBookingData context)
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
            var model = await _context.Users.OrderByDescending(c => c.Id).ToListAsync();

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Roles"] = new SelectList(_context.Roles.OrderBy(r => r.RoleName), "Id", "RoleName");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(User model)
        {
            //if (ModelState.IsValid)
            //{
            //    return View(model);
            //}

            if(!( await _context.Users.AnyAsync(u => u.Id == model.Id) && await _context.Users.AnyAsync(u=> u.Email == model.Email)))
            {
                var restaurant = _context.Restaurants.FirstOrDefaultAsync(c => c.Id == model.RestaurantId);
                if (restaurant == null)
                {
                    ModelState.AddModelError("Restaurant", "Restaurant doesn't exist");
                }

                ViewData["Roles"] = new SelectList(_context.Roles.OrderBy(r => r.RoleName), "Id", "RoleName",model.RoleId);

                model.PasswordHash = clsPasswordHashing.ComputeHash(model.PasswordHash);

                model.Email = model.Email.ToLower().Trim();
                model.Username = model.Email;
                model.FullName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(model.FullName ?? string.Empty).Trim();

                _context.Users.Add(model);
                _context.SaveChanges();

            }

            return RedirectToAction("Get");
        }
    }
}
