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
            new Room() {id = 1, name = "Room 1", capacity = 20, hasProjector = true, isActive = true},
            new Room() {id = 2,  name = "Room 2",capacity = 20, hasProjector = true, isActive = false},
            new Room() {id = 3,   name = "Room 3",capacity = 19, hasProjector = true, isActive = true},
            new Room() {id = 4,   name = "Room 4",capacity = 100, hasProjector = true, isActive = true},
        };
        
        
       
        [HttpGet]
        public IActionResult Get([FromQuery] int minCapacity,  [FromQuery] bool hasProjector, [FromQuery] bool activeOnly )
         {
             var r  = Rooms.Where(r => (r.capacity >= minCapacity && r.hasProjector == hasProjector && r.isActive == activeOnly));
             if (r.FirstOrDefault() == null) return NotFound();
            return Ok(r);
        }
        
        
    //    [HttpGet]
     //   [Route("{id}")]
      //  public IActionResult GetById(int id)
       // {
       //      var room = Rooms.FirstOrDefault(x => x.id == id);
        //     
        //     if (room == null) return NotFound();
         //   
         //   return Ok(room);
       // }
        
        
        [HttpPost]
        public IActionResult Post(CreateRoomDTO createRoomDTO)
        {
            var room = new Room()
            {
                id = Rooms.Count + 1,
                name = createRoomDTO.name,
            };
            Rooms.Add(room);
            return Created();
        }
    }
}
