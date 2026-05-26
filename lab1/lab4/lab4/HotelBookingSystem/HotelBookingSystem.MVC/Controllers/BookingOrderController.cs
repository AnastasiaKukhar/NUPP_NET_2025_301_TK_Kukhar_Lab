using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Infrastructure;
using HotelBookingSystem.Infrastructure.Models;

namespace HotelBookingSystem.MVC.Controllers
{
    public class BookingOrderController : Controller
    {
        private readonly HotelBookingSystemContext _context;

        public BookingOrderController(HotelBookingSystemContext context)
        {
            _context = context;
        }

        // GET: BookingOrder
        public async Task<IActionResult> Index()
        {
            var hotelBookingSystemContext = _context.BookingOrders.Include(b => b.Guest).Include(b => b.Room);
            return View(await hotelBookingSystemContext.ToListAsync());
        }

        // GET: BookingOrder/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookingOrderModel = await _context.BookingOrders
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bookingOrderModel == null)
            {
                return NotFound();
            }

            return View(bookingOrderModel);
        }

        // GET: BookingOrder/Create
        public IActionResult Create()
        {
            ViewData["GuestId"] = new SelectList(_context.Guests, "Id", "Email");
            ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "Number");
            return View();
        }

        // POST: BookingOrder/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,GuestId,RoomId,StartDate,EndDate,TotalPrice")] BookingOrderModel bookingOrderModel)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
            }

            if (ModelState.IsValid)
            {
                bookingOrderModel.Id = Guid.NewGuid();

                bookingOrderModel.StartDate = DateTime.SpecifyKind(bookingOrderModel.StartDate, DateTimeKind.Utc);
                bookingOrderModel.EndDate = DateTime.SpecifyKind(bookingOrderModel.EndDate, DateTimeKind.Utc);

                _context.Add(bookingOrderModel);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["GuestId"] = new SelectList(_context.Guests, "Id", "Email", bookingOrderModel.GuestId);
            ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "Number", bookingOrderModel.RoomId);

            return View(bookingOrderModel);
        }

        // GET: BookingOrder/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookingOrderModel = await _context.BookingOrders.FindAsync(id);
            if (bookingOrderModel == null)
            {
                return NotFound();
            }
            ViewData["GuestId"] = new SelectList(_context.Guests, "Id", "Email", bookingOrderModel.GuestId);
            ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "Number", bookingOrderModel.RoomId);
            return View(bookingOrderModel);
        }

        // POST: BookingOrder/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,GuestId,RoomId,StartDate,EndDate,TotalPrice")] BookingOrderModel bookingOrderModel)
        {
            if (id != bookingOrderModel.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Guest");
            ModelState.Remove("Room");

            if (ModelState.IsValid)
            {
                try
                {
                    bookingOrderModel.StartDate = DateTime.SpecifyKind(bookingOrderModel.StartDate, DateTimeKind.Utc);
                    bookingOrderModel.EndDate = DateTime.SpecifyKind(bookingOrderModel.EndDate, DateTimeKind.Utc);

                    _context.Update(bookingOrderModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingOrderModelExists(bookingOrderModel.Id))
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

            ViewData["GuestId"] = new SelectList(_context.Guests, "Id", "FullName", bookingOrderModel.GuestId);
            ViewData["RoomId"] = new SelectList(_context.Rooms, "Id", "Number", bookingOrderModel.RoomId);

            return View(bookingOrderModel);
        }

        // GET: BookingOrder/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookingOrderModel = await _context.BookingOrders
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (bookingOrderModel == null)
            {
                return NotFound();
            }

            return View(bookingOrderModel);
        }

        // POST: BookingOrder/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var bookingOrderModel = await _context.BookingOrders.FindAsync(id);
            if (bookingOrderModel != null)
            {
                _context.BookingOrders.Remove(bookingOrderModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookingOrderModelExists(Guid id)
        {
            return _context.BookingOrders.Any(e => e.Id == id);
        }
    }
}
