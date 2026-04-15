using LAB06Tuto.DTOs;
using LAB06Tuto.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAB06Tuto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase

    {
        public static List<Room> Rooms = new List<Room>()
        {
            new Room()
            {
                id = 1, name = "Room 1", capacity = 20, hasProjector = true, isActive = true, buildingCode = "A"
            },
            new Room()
            {
                id = 2, name = "Room 2", capacity = 20, hasProjector = true, isActive = false, buildingCode = "B"
            },
            new Room()
            {
                id = 3, name = "Room 3", capacity = 19, hasProjector = true, isActive = true, buildingCode = "A"
            },
            new Room()
            {
                id = 4, name = "Room 4", capacity = 100, hasProjector = true, isActive = true, buildingCode = "B"
            },
        };


        [HttpGet]
        public IActionResult Get([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector,
            [FromQuery] bool? activeOnly)
        {
            var r = Rooms.Where(r => (
                (!minCapacity.HasValue || r.capacity >= minCapacity)
                && (!hasProjector.HasValue || r.hasProjector == hasProjector)
                && (!activeOnly.HasValue || r.isActive == activeOnly)));
            if (r.FirstOrDefault() == null) return NotFound();
            return Ok(r);
        }


        [HttpGet]
        [Route("{id}")]
        public IActionResult GetById(int id)
        {
            var room = Rooms.FirstOrDefault(x => x.id == id);

            if (room == null) return NotFound();

            return Ok(room);
        }

        [HttpGet]
        [Route("building/{buildingCode}")]
        public IActionResult GetByBuildingCode(string buildingCode)
        {
            var room = Rooms.Where(r => r.buildingCode == buildingCode);
            if (room.FirstOrDefault() == null) return NotFound();
            return Ok(room);
        }


        [HttpPost]
        public IActionResult Post(CreateRoomDTO createRoomDTO)
        {
            var room = new Room()
            {
                id = Rooms.Count + 1,
                name = createRoomDTO.name,
                buildingCode = createRoomDTO.buildingCode,
                isActive = createRoomDTO.isActive,
                floor = createRoomDTO.floor,
                hasProjector = createRoomDTO.hasProjector,
                capacity = createRoomDTO.capacity
            };
            Rooms.Add(room);
            return Created();
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult Put(int id, CreateRoomDTO updateRoomDTO)
        {
           

            var r = Rooms.FirstOrDefault(r => r.id == id);
            if (r == null)
            {
                return NotFound();
            }

            r.name = updateRoomDTO.name;
            r.buildingCode = updateRoomDTO.buildingCode;
            r.isActive = updateRoomDTO.isActive;
            r.floor = updateRoomDTO.floor;
            r.hasProjector = updateRoomDTO.hasProjector;
            r.capacity = updateRoomDTO.capacity;
            return Ok(r);
        }


        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete(int id)
        {
            
            var r = Rooms.FirstOrDefault(r => r.id == id);
            if (r == null)
            {
                return NotFound();
            }
            bool reserved = ReservationsController.Reservations.Any(res => res.roomId == r.id);
            if (reserved)
            {
                return Conflict();
            }
            
            Rooms.Remove(r);
            return NoContent();
        }
    }
}