using HotelBookingSystem.Infrastructure;
using HotelBookingSystem.Infrastructure.Models;
using HotelBookingSystem.REST.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.REST.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingOrdersController : ControllerBase
{
    private readonly HotelBookingSystemContext _context;

    public BookingOrdersController(HotelBookingSystemContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingOrderResponseModel>>> GetAll()
    {
        List<BookingOrderModel> bookings = await _context.BookingOrders
            .Include(b => b.Guest)
            .Include(b => b.Room)
            .ToListAsync();

        List<BookingOrderResponseModel> result = bookings.Select(b => new BookingOrderResponseModel
        {
            Id = b.Id,
            GuestId = b.GuestId,
            GuestName = b.Guest != null ? b.Guest.FullName : string.Empty,
            RoomId = b.RoomId,
            RoomNumber = b.Room != null ? b.Room.Number : 0,
            StartDate = b.StartDate,
            EndDate = b.EndDate,
            TotalPrice = b.TotalPrice
        }).ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookingOrderResponseModel>> GetById(Guid id)
    {
        BookingOrderModel? booking = await _context.BookingOrders
            .Include(b => b.Guest)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return NotFound();
        }

        BookingOrderResponseModel result = new BookingOrderResponseModel
        {
            Id = booking.Id,
            GuestId = booking.GuestId,
            GuestName = booking.Guest != null ? booking.Guest.FullName : string.Empty,
            RoomId = booking.RoomId,
            RoomNumber = booking.Room != null ? booking.Room.Number : 0,
            StartDate = booking.StartDate,
            EndDate = booking.EndDate,
            TotalPrice = booking.TotalPrice
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<BookingOrderResponseModel>> Create(BookingOrderCreateModel model)
    {
        GuestModel? guest = await _context.Guests.FindAsync(model.GuestId);

        if (guest == null)
        {
            return BadRequest("guest not found");
        }

        RoomModel? room = await _context.Rooms.FindAsync(model.RoomId);

        if (room == null)
        {
            return BadRequest("room not found");
        }

        int days = (model.EndDate - model.StartDate).Days;

        if (days <= 0)
        {
            return BadRequest("end date must be greater than start date");
        }

        BookingOrderModel booking = new BookingOrderModel
        {
            Id = Guid.NewGuid(),
            GuestId = model.GuestId,
            RoomId = model.RoomId,
            StartDate = DateTime.SpecifyKind(model.StartDate, DateTimeKind.Utc),
            EndDate = DateTime.SpecifyKind(model.EndDate, DateTimeKind.Utc),
            TotalPrice = days * room.PricePerNight
        };

        _context.BookingOrders.Add(booking);

        await _context.SaveChangesAsync();

        BookingOrderResponseModel result = new BookingOrderResponseModel
        {
            Id = booking.Id,
            GuestId = guest.Id,
            GuestName = guest.FullName,
            RoomId = room.Id,
            RoomNumber = room.Number,
            StartDate = booking.StartDate,
            EndDate = booking.EndDate,
            TotalPrice = booking.TotalPrice
        };

        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, BookingOrderCreateModel model)
    {
        BookingOrderModel? booking = await _context.BookingOrders.FindAsync(id);

        if (booking == null)
        {
            return NotFound();
        }

        GuestModel? guest = await _context.Guests.FindAsync(model.GuestId);

        if (guest == null)
        {
            return BadRequest("guest not found");
        }

        RoomModel? room = await _context.Rooms.FindAsync(model.RoomId);

        if (room == null)
        {
            return BadRequest("room not found");
        }

        int days = (model.EndDate - model.StartDate).Days;

        if (days <= 0)
        {
            return BadRequest("end date must be greater than start date");
        }

        booking.GuestId = model.GuestId;
        booking.RoomId = model.RoomId;
        booking.StartDate = DateTime.SpecifyKind(model.StartDate, DateTimeKind.Utc);
        booking.EndDate = DateTime.SpecifyKind(model.EndDate, DateTimeKind.Utc);
        booking.TotalPrice = days * room.PricePerNight;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        BookingOrderModel? booking = await _context.BookingOrders.FindAsync(id);

        if (booking == null)
        {
            return NotFound();
        }

        _context.BookingOrders.Remove(booking);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}