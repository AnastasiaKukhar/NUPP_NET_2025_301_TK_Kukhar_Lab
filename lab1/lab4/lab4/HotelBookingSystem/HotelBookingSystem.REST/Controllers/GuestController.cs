using HotelBookingSystem.Common;
using HotelBookingSystem.Infrastructure.Models;
using HotelBookingSystem.REST.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.REST.Controllers;

[ApiController]
[Route("api/guests")]
public class GuestsController : ControllerBase
{
    private readonly ICrudServiceAsync<GuestModel> _guestService;

    public GuestsController(ICrudServiceAsync<GuestModel> guestService)
    {
        _guestService = guestService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestResponseModel>>> GetAll()
    {
        IEnumerable<GuestModel> guests = await _guestService.ReadAllAsync();

        IEnumerable<GuestResponseModel> result = guests.Select(g => new GuestResponseModel
        {
            Id = g.Id,
            FullName = g.FullName,
            PhoneNumber = g.PhoneNumber,
            Email = g.Email
        });

        return Ok(result);
    }

    [HttpGet("page/{page}/amount/{amount}")]
    public async Task<ActionResult<IEnumerable<GuestResponseModel>>> GetPage(int page, int amount)
    {
        IEnumerable<GuestModel> guests = await _guestService.ReadAllAsync(page, amount);

        IEnumerable<GuestResponseModel> result = guests.Select(g => new GuestResponseModel
        {
            Id = g.Id,
            FullName = g.FullName,
            PhoneNumber = g.PhoneNumber,
            Email = g.Email
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GuestResponseModel>> GetById(Guid id)
    {
        try
        {
            GuestModel guest = await _guestService.ReadAsync(id);

            GuestResponseModel result = new GuestResponseModel
            {
                Id = guest.Id,
                FullName = guest.FullName,
                PhoneNumber = guest.PhoneNumber,
                Email = guest.Email
            };

            return Ok(result);
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<GuestResponseModel>> Create(GuestCreateModel model)
    {
        GuestModel guest = new GuestModel
        {
            Id = Guid.NewGuid(),
            FullName = model.FullName,
            PhoneNumber = model.PhoneNumber,
            Email = model.Email
        };

        await _guestService.CreateAsync(guest);

        GuestResponseModel result = new GuestResponseModel
        {
            Id = guest.Id,
            FullName = guest.FullName,
            PhoneNumber = guest.PhoneNumber,
            Email = guest.Email
        };

        return CreatedAtAction(nameof(GetById), new { id = guest.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, GuestCreateModel model)
    {
        try
        {
            GuestModel guest = await _guestService.ReadAsync(id);

            guest.FullName = model.FullName;
            guest.PhoneNumber = model.PhoneNumber;
            guest.Email = model.Email;

            await _guestService.UpdateAsync(guest);

            return NoContent();
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            GuestModel guest = await _guestService.ReadAsync(id);

            await _guestService.RemoveAsync(guest);

            return NoContent();
        }
        catch
        {
            return NotFound();
        }
    }
}