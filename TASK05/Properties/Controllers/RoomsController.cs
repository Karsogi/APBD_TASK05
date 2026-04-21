using TASK05.Properties.Models;

namespace TASK05.Properties.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll(int? minCapacity, bool? hasProjector, bool? activeOnly)
    {
        var query = DataStore.Rooms.AsQueryable();

        if (minCapacity.HasValue)
            query = query.Where(r => r.Capacity >= minCapacity);

        if (hasProjector.HasValue)
            query = query.Where(r => r.HasProjector == hasProjector);

        if (activeOnly == true)
            query = query.Where(r => r.IsActive);

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();
        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding(string buildingCode)
    {
        var rooms = DataStore.Rooms.Where(r => r.BuildingCode == buildingCode).ToList();
        return Ok(rooms);
    }

    [HttpPost]
    public IActionResult Create(Room room)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        room.Id = DataStore.NextRoomId;
        DataStore.Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Room updated)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();

        room.Name = updated.Name;
        room.BuildingCode = updated.BuildingCode;
        room.Floor = updated.Floor;
        room.Capacity = updated.Capacity;
        room.HasProjector = updated.HasProjector;
        room.IsActive = updated.IsActive;

        return Ok(room);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();

        var hasReservations = DataStore.Reservations.Any(r => r.RoomId == id);
        if (hasReservations) return Conflict();

        DataStore.Rooms.Remove(room);

        return NoContent();
    }
}