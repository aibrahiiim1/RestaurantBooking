using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantBooking.UI.Data;
using RestaurantBooking.UI.Models;

namespace RestaurantBooking.UI.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly RestaurantBookingData _context;

        public ReservationsController(RestaurantBookingData context)
        {
            _context = context;
        }

        // GET: Reservations
        public async Task<IActionResult> Index()
        {
            var restaurantBookingData = _context.Reservations.Include(r => r.CreatedByPrincipal).Include(r => r.Customer).Include(r => r.ReservationType).Include(r => r.Table);
            return View(await restaurantBookingData.ToListAsync());
        }

        // GET: Reservations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.CreatedByPrincipal)
                .Include(r => r.Customer)
                .Include(r => r.ReservationType)
                .Include(r => r.Table)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // GET: Reservations/Create
        public IActionResult Create()
        {
            ViewData["CreatedByPrincipalId"] = new SelectList(_context.Principals, "Id", "Id");
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Email");
            ViewData["ReservationTypeId"] = new SelectList(_context.ReservationTypes, "Id", "Id");
            ViewData["TableId"] = new SelectList(_context.Tables, "Id", "Id");
            return View();
        }

        // POST: Reservations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CustomerId,StartTime,EndTime,NumberOfGuests,CancelReason,StatusId,ReservationTypeId,PromotionsId,ReservationNote,CreatedTime,CreatedByPrincipalId,UpdatedTime,TableId")] Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reservation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CreatedByPrincipalId"] = new SelectList(_context.Principals, "Id", "Id", reservation.CreatedByPrincipalId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Email", reservation.CustomerId);
            ViewData["ReservationTypeId"] = new SelectList(_context.ReservationTypes, "Id", "Id", reservation.ReservationTypeId);
            ViewData["TableId"] = new SelectList(_context.Tables, "Id", "Id", reservation.TableId);
            return View(reservation);
        }

        // GET: Reservations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }
            ViewData["CreatedByPrincipalId"] = new SelectList(_context.Principals, "Id", "Id", reservation.CreatedByPrincipalId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Email", reservation.CustomerId);
            ViewData["ReservationTypeId"] = new SelectList(_context.ReservationTypes, "Id", "Id", reservation.ReservationTypeId);
            ViewData["TableId"] = new SelectList(_context.Tables, "Id", "Id", reservation.TableId);
            return View(reservation);
        }

        // POST: Reservations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CustomerId,StartTime,EndTime,NumberOfGuests,CancelReason,StatusId,ReservationTypeId,PromotionsId,ReservationNote,CreatedTime,CreatedByPrincipalId,UpdatedTime,TableId")] Reservation reservation)
        {
            if (id != reservation.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationExists(reservation.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CreatedByPrincipalId"] = new SelectList(_context.Principals, "Id", "Id", reservation.CreatedByPrincipalId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Email", reservation.CustomerId);
            ViewData["ReservationTypeId"] = new SelectList(_context.ReservationTypes, "Id", "Id", reservation.ReservationTypeId);
            ViewData["TableId"] = new SelectList(_context.Tables, "Id", "Id", reservation.TableId);
            return View(reservation);
        }

        // GET: Reservations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.CreatedByPrincipal)
                .Include(r => r.Customer)
                .Include(r => r.ReservationType)
                .Include(r => r.Table)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // POST: Reservations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservations.Any(e => e.Id == id);
        }
    }
}
