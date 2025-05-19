using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamMazeProjectWebservice.Models;
using NuGet.Packaging.Signing;
using Microsoft.AspNetCore.Cors;

namespace ExamMazeProjectWebservice.Controllers
{
    [EnableCors("PolicyAll")]
    [ApiController]
    [Route("api/[controller]")]
    public class PlayersController : Controller
    {
        private readonly MazeDbContext _context;

        public PlayersController(MazeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Player>>> GetPlayers() =>
       await _context.Players.ToListAsync();

        [HttpGet("{name}")]
        public async Task<ActionResult<Player>> GetPlayer(string name)
        {
            var player = await _context.Players.FindAsync(name);
            if (player == null) return NotFound();
            return player;
        }

        [HttpPost("{name}")]
        public async Task<ActionResult<Player>> PostPlayer(string name)
        {
            Player player = new Player();
            player.Name = name;

            player.CreatedAt = DateTime.UtcNow;
            _context.Players.Add(player);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPlayer), new { name = player.Name }, player);
        }

        [HttpPut("{name}")]
        public async Task<IActionResult> PutPlayer(string name)
        {
            var existingPlayer = await _context.Players.FirstOrDefaultAsync(p => p.Name == name);
            if (existingPlayer != null)
            {

                await _context.SaveChangesAsync();
                return NoContent();
            }

            else
            {
                Player player = new Player();
                player.Name = name;
                player.CreatedAt = DateTime.UtcNow;
                _context.Players.Add(player);

                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetPlayer), new { name = player.Name }, player);
            }
        }

        [HttpDelete("{name}")]
        public async Task<IActionResult> DeletePlayer(string name)
        {
            var player = await _context.Players.FindAsync(name);
            if (player == null) return NotFound();
            _context.Players.Remove(player);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
