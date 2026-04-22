using Microsoft.AspNetCore.Mvc;
using WebApplication2137.Models;
using WebApplication2137.Data;

namespace WebApplication2137.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    public static List<Room> rooms = DataClass.Rooms;
    //note
    // return Ok(); // 200
    // return Created(); // 201
    // return NoContent(); // 204
    // return BadRequest(); // 400
    // return NotFound(); // 404
    // return Problem(); // 500

    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int? minCapacity,[FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var result = rooms.AsEnumerable();

        if (minCapacity.HasValue)
            result = result.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            result = result.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly == true)
            result = result.Where(r => r.IsActive);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var room = rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
            return NotFound($"Room with id {id} not found");

        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding(string buildingCode)
    {
        var result = rooms.Where(r => r.BuildingCode == buildingCode);

        return Ok(result);
    }

    [HttpPost]
    public IActionResult Add(Room dto)
    {
        var room = new Room
        {
            Id = rooms.Max(r => r.Id) + 1,
            Name = dto.Name,
            BuildingCode = dto.BuildingCode,
            Floor = dto.Floor,
            Capacity = dto.Capacity,
            HasProjector = dto.HasProjector,
            IsActive = dto.IsActive
        };

        rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Room updateDto)
    {
        var room = rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
            return NotFound($"Room with id {id} not found");

        room.Name = updateDto.Name;
        room.BuildingCode = updateDto.BuildingCode;
        room.Floor = updateDto.Floor;
        room.Capacity = updateDto.Capacity;
        room.HasProjector = updateDto.HasProjector;
        room.IsActive = updateDto.IsActive;

        return NoContent();
    }


    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
            return NotFound($"Room with id {id} not found");
        if (DataClass.Reservations.Any(r => r.Id == id))
            return Conflict("Room has reservations");

        return NoContent();
    }
}