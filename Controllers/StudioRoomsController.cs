using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoStudioApi.Data;
using PhotoStudioApi.Models;

namespace PhotoStudioApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudioRoomsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudioRoomsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudioRoom>>> GetRooms()
        {
            return await _context.StudioRooms.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudioRoom>> GetRoom(int id)
        {
            var room = await _context.StudioRooms.FindAsync(id);

            if (room == null)
            {
                return NotFound();
            }

            return room;
        }

        [HttpPost]
        public async Task<ActionResult<StudioRoom>> CreateRoom(StudioRoom room)
        {
            _context.StudioRooms.Add(room);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(int id, StudioRoom room)
        {
            if (id != room.Id)
            {
                return BadRequest();
            }

            _context.Entry(room).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _context.StudioRooms.FindAsync(id);

            if (room == null)
            {
                return NotFound();
            }

            _context.StudioRooms.Remove(room);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}