using HotelBookingSystem.Common;
using HotelBookingSystem.Infrastructure.Models;
using HotelBookingSystem.REST.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.REST.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly ICrudServiceAsync<RoomModel> _roomService;

    public RoomsController(ICrudServiceAsync<RoomModel> roomService)
    {
        _roomService = roomService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomResponseModel>>> GetAll()
    {
        IEnumerable<RoomModel> rooms = await _roomService.ReadAllAsync();

        IEnumerable<RoomResponseModel> result = rooms.Select(MapToResponse);

        return Ok(result);
    }

    [HttpGet("page/{page}/amount/{amount}")]
    public async Task<ActionResult<IEnumerable<RoomResponseModel>>> GetPage(int page, int amount)
    {
        IEnumerable<RoomModel> rooms = await _roomService.ReadAllAsync(page, amount);

        IEnumerable<RoomResponseModel> result = rooms.Select(MapToResponse);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RoomResponseModel>> GetById(Guid id)
    {
        try
        {
            RoomModel room = await _roomService.ReadAsync(id);

            return Ok(MapToResponse(room));
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<RoomResponseModel>> Create(RoomCreateModel model)
    {
        RoomModel room;

        if (model.RoomType.ToLower() == "standard")
        {
            room = new StandardRoomModel
            {
                Id = Guid.NewGuid(),
                Number = model.Number,
                PricePerNight = model.PricePerNight,
                IsAvailable = model.IsAvailable,
                BedsCount = model.BedsCount,
                HasTv = model.HasTv,
                HasWiFi = model.HasWiFi
            };
        }
        else if (model.RoomType.ToLower() == "luxury")
        {
            room = new LuxuryRoomModel
            {
                Id = Guid.NewGuid(),
                Number = model.Number,
                PricePerNight = model.PricePerNight,
                IsAvailable = model.IsAvailable,
                HasJacuzzi = model.HasJacuzzi,
                HasMiniBar = model.HasMiniBar,
                RoomsCount = model.RoomsCount
            };
        }
        else
        {
            return BadRequest("room type must be standard or luxury");
        }

        await _roomService.CreateAsync(room);

        RoomResponseModel result = MapToResponse(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, RoomCreateModel model)
    {
        try
        {
            RoomModel room = await _roomService.ReadAsync(id);

            room.Number = model.Number;
            room.PricePerNight = model.PricePerNight;
            room.IsAvailable = model.IsAvailable;

            if (room is StandardRoomModel standardRoom)
            {
                standardRoom.BedsCount = model.BedsCount;
                standardRoom.HasTv = model.HasTv;
                standardRoom.HasWiFi = model.HasWiFi;
            }

            if (room is LuxuryRoomModel luxuryRoom)
            {
                luxuryRoom.HasJacuzzi = model.HasJacuzzi;
                luxuryRoom.HasMiniBar = model.HasMiniBar;
                luxuryRoom.RoomsCount = model.RoomsCount;
            }

            await _roomService.UpdateAsync(room);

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
            RoomModel room = await _roomService.ReadAsync(id);

            await _roomService.RemoveAsync(room);

            return NoContent();
        }
        catch
        {
            return NotFound();
        }
    }

    private static RoomResponseModel MapToResponse(RoomModel room)
    {
        string roomType = "room";

        if (room is StandardRoomModel)
        {
            roomType = "standard";
        }

        if (room is LuxuryRoomModel)
        {
            roomType = "luxury";
        }

        return new RoomResponseModel
        {
            Id = room.Id,
            Number = room.Number,
            PricePerNight = room.PricePerNight,
            IsAvailable = room.IsAvailable,
            RoomType = roomType
        };
    }
}