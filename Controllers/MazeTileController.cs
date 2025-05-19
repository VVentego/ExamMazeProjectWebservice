using ExamMazeProjectWebservice.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamMazeProjectWebservice.Controllers
{
    [EnableCors("PolicyAll")]
    [ApiController]
    [Route("api/[controller]")]
    public class MazeTileController : ControllerBase
    {
        private readonly MazeDbContext _context;

        public MazeTileController(MazeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MazeTile>>> GetTiles() =>
            await _context.MazeTiles.ToListAsync();

        [HttpGet("{name}")]
        public async Task<ActionResult<MazeTile>> GetTile(string name)
        {
            var tile = await _context.MazeTiles.FindAsync(name);
            if (tile == null) return NotFound();
            return tile;
        }

        [HttpPost]
        public async Task<ActionResult<MazeTile>> PostTile(MazeTile tile)
        {
            _context.MazeTiles.Add(tile);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTile), new { id = tile.MazeName }, tile);
        }

        [HttpPut("{name}")]
        public async Task<IActionResult> PutTile(string name, MazeTile tile)
        {
            if (name != tile.MazeName) return BadRequest();
            _context.Entry(tile).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{name}")]
        public async Task<IActionResult> DeleteTile(string name)
        {
            var tile = await _context.MazeTiles.FindAsync(name);
            if (tile == null) return NotFound();
            _context.MazeTiles.Remove(tile);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
