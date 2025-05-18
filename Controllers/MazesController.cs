using ExamMazeProjectWebservice.Models;
using ExamMazeProjectWebservice;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Cors;

[EnableCors("PolicyAll")]
[ApiController]
[Route("api/[controller]")]
public class MazeController : ControllerBase
{
    private readonly MazeDbContext _context;

    public MazeController(MazeDbContext context)
    {
        _context = context;
    }

    // GET: api/Maze
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Maze>>> GetMazes()
    {
        return await _context.Mazes.Include(m => m.Tiles).ToListAsync();
    }

    // GET: api/Maze/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Maze>> GetMaze(int id)
    {
        var maze = await _context.Mazes.Include(m => m.Tiles).FirstOrDefaultAsync(m => m.MazeId == id);
        if (maze == null) return NotFound();
        return maze;
    }

    // GET: api/Maze/BySize?rows=5&cols=5
    [HttpGet("BySize")]
    public async Task<ActionResult<IEnumerable<Maze>>> GetMazesBySize(int rows, int cols)
    {
        var mazes = await _context.Mazes
            .Include(m => m.Tiles)
            .Where(m => m.Tiles!.Any() &&
                        m.Tiles!.Max(t => t.RowIndex) + 1 == rows &&
                        m.Tiles!.Max(t => t.ColumnIndex) + 1 == cols)
            .ToListAsync();

        return mazes;
    }

    // POST: api/Maze
    [HttpPost]
    public async Task<ActionResult<Maze>> PostMaze(Maze maze)
    {
        _context.Mazes.Add(maze);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMaze), new { id = maze.MazeId }, maze);
    }

    // PUT: api/Maze/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMaze(int id, Maze maze)
    {
        if (id != maze.MazeId) return BadRequest();

        _context.Entry(maze).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Maze/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMaze(int id)
    {
        var maze = await _context.Mazes.FindAsync(id);
        if (maze == null) return NotFound();

        _context.Mazes.Remove(maze);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}