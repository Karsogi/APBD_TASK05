using TASK05.Properties.Models;

namespace TASK05.Properties.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll(DateOnly? date, string? status, int? roomId)
    {
        var query = DataStore.Reservations.AsQueryable();

        if (date.HasValue)
            query = query.Where(r => r.Date == date.Value);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status == status);

        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();
        return Ok(res);
    }

    [HttpPost]
    public IActionResult Create(Reservation reservation)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (reservation.EndTime <= reservation.StartTime)
            return BadRequest();

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null) return NotFound();
        if (!room.IsActive) return Conflict();

        var overlap = DataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime
        );

        if (overlap) return Conflict();

        reservation.Id = DataStore.NextReservationId;
        DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Reservation updated)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (updated.EndTime <= updated.StartTime)
            return BadRequest();

        var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();

        res.RoomId = updated.RoomId;
        res.OrganizerName = updated.OrganizerName;
        res.Topic = updated.Topic;
        res.Date = updated.Date;
        res.StartTime = updated.StartTime;
        res.EndTime = updated.EndTime;
        res.Status = updated.Status;

        return Ok(res);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();

        DataStore.Reservations.Remove(res);

        return NoContent();
    }
}