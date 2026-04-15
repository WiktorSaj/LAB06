using LAB06Tuto.DTOs;
using LAB06Tuto.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAB06Tuto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase

    {
        public static List<Reservation> Reservations = new List<Reservation>()
        {
            new Reservation()
            {
                id = 1, roomId = 1, organizerName = "Nowak", topic = "Organizacja pracy",
                date = new DateOnly(2020, 1, 1), startTime = new TimeOnly(9,0), endTime = new TimeOnly(10,30), status = "confirmed"
            },
            new Reservation()
            {
                id = 2, roomId = 2, organizerName = "Nowak", topic = "Organizacja pracy",
                date = new DateOnly(2020, 2, 2), startTime = new TimeOnly(9,0), endTime = new TimeOnly(10,30), status = "confirmed"
            },
            new Reservation()
            {
                id = 3, roomId = 3, organizerName = "Kowalski", topic = "Spotkanie zarządu",
                date = new DateOnly(2020, 3, 3), startTime = new TimeOnly(9,0), endTime = new TimeOnly(10,30), status = "planned"
            },
            new Reservation()
            {
                id = 4, roomId = 4, organizerName = "Kowalski", topic = "Spotkanie zarządu",
                date = new DateOnly(2020, 4, 4), startTime = new TimeOnly(9,0), endTime = new TimeOnly(10,30), status = "confirmed"
            },
            new Reservation()
            {
                id = 5, roomId = 2, organizerName = "Wiśniewski", topic = "Szkolenie BHP",
                date = new DateOnly(2020, 5, 5), startTime = new TimeOnly(9,0), endTime = new TimeOnly(10,30), status = "confirmed"
            },
            new Reservation()
            {
                id = 6, roomId = 3, organizerName = "Wiśniewski", topic = "Szkolenie BHP",
                date = new DateOnly(2020, 6, 6), startTime = new TimeOnly(9,0), endTime = new TimeOnly(10,30), status = "planned"
            }
            
        };


        [HttpGet]
        public IActionResult Get([FromQuery] DateOnly? date, [FromQuery] string? status, [FromQuery] int? roomId)
        {
            var r = Reservations.Where(r => (
                (!date.HasValue || r.date == date.Value)
                && (string.IsNullOrEmpty(status) || r.status == status)
                && (!roomId.HasValue || r.roomId == roomId.Value)));
            if (r.FirstOrDefault() == null) return NotFound();
            return Ok(r);
        }


        [HttpGet]
        [Route("{id}")]
        public IActionResult GetById(int id)
        {
            var r = Reservations.FirstOrDefault(x => x.id == id);

            if (r == null) return NotFound();

            return Ok(r);
        }

        

        [HttpPost]
        public IActionResult Post(CreateReservationDTO createReservationDTO)
        {
            if (createReservationDTO.startTime >= createReservationDTO.endTime)
            {
                return BadRequest();
            }

            var room = RoomsController.Rooms.FirstOrDefault(r => r.id == createReservationDTO.roomId);

            if (room == null || !room.isActive)
            {
                return BadRequest();
            }

            var overlap = Reservations.Any(res =>
                res.roomId == createReservationDTO.roomId &&
                res.date == createReservationDTO.date &&
                res.startTime < createReservationDTO.endTime &&
                res.endTime > createReservationDTO.startTime
            );
            if (overlap)
            {
                return Conflict();
            }
            var r = new Reservation()
            {
                id = Reservations.Count + 1,
                roomId = createReservationDTO.roomId,
                organizerName = createReservationDTO.organizerName,
                topic = createReservationDTO.topic,
                date = createReservationDTO.date,
                startTime = createReservationDTO.startTime,
                endTime = createReservationDTO.endTime,
                status = createReservationDTO.status
            };
            Reservations.Add(r);
            return Created();
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult Put(int id, CreateReservationDTO updateReservationDTO)
        {
           
            var r = Reservations.FirstOrDefault(r => r.id == id);
            if (r == null)
            {
                return NotFound();
            }
            
            if (updateReservationDTO.startTime >= updateReservationDTO.endTime)
            {
                return BadRequest();
            }
            var room = RoomsController.Rooms.FirstOrDefault(r => r.id == updateReservationDTO.roomId);

            if (room == null || !room.isActive)
            {
                return BadRequest();
            }
            
            var overlap = Reservations.Any(res =>
                res.id != id &&
                res.roomId == updateReservationDTO.roomId &&
                res.date == updateReservationDTO.date &&
                res.startTime < updateReservationDTO.endTime &&
                res.endTime > updateReservationDTO.startTime
            );
            if (overlap)
            {
                return Conflict();
            }

            r.roomId = updateReservationDTO.roomId;
            r.organizerName = updateReservationDTO.organizerName;
            r.topic = updateReservationDTO.topic;
            r.date = updateReservationDTO.date;
            r.startTime = updateReservationDTO.startTime;
            r.endTime = updateReservationDTO.endTime;
            r.status = updateReservationDTO.status;
            return Ok(r);
        }


        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete(int id)
        {
            
            var r = Reservations.FirstOrDefault(r => r.id == id);
            if (r == null)
            {
                return NotFound();
            }
            
            Reservations.Remove(r);
            return NoContent();
        }
    }
}