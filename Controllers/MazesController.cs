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
    [HttpGet("{name}")]
    public async Task<ActionResult<Maze>> GetMaze(string name)
    {
        var maze = await _context.Mazes.Include(m => m.Tiles).FirstOrDefaultAsync(m => m.Name == name);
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
        return CreatedAtAction(nameof(GetMaze), new { name = maze.Name }, maze);
    }

    // PUT: api/Maze/5
    [HttpPut("{name}")]
    public async Task<IActionResult> PutMaze(string name, Maze maze)
    {
        if (name != maze.Name) return BadRequest();

        _context.Entry(maze).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Maze/5
    [HttpDelete("{name}")]
    public async Task<IActionResult> DeleteMaze(string name)
    {
        var maze = await _context.Mazes.FindAsync(name);
        if (maze == null) return NotFound();

        _context.Mazes.Remove(maze);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("GenerateMaze")]
    public async Task<IActionResult> GenerateMaze(int rows, int columns)
    {
        if (rows < 2 || columns < 2)
            return BadRequest("Maze must be at least 2x2 in size.");

        string mazeName = $"Maze{rows}x{columns}";

        // Delete any existing maze with same name
        var existingMaze = await _context.Mazes
            .Include(m => m.Tiles)
            .FirstOrDefaultAsync(m => m.Name == mazeName);

        if (existingMaze != null)
        {
            _context.MazeTiles.RemoveRange(existingMaze.Tiles);
            _context.Mazes.Remove(existingMaze);
            await _context.SaveChangesAsync();
        }

        // Create new maze
        var newMaze = new Maze
        {
            Name = mazeName,
            CreatedAt = DateTime.UtcNow,
            Tiles = new List<MazeTile>()
        };

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                string tileType = (row == 0 || row == rows - 1 || col == 0 || col == columns - 1) ? "W" : "T";

                newMaze.Tiles.Add(new MazeTile
                {
                    RowIndex = row,
                    ColumnIndex = col,
                    TileType = tileType,
                    Maze = newMaze
                });
            }
        }

        _context.Mazes.Add(newMaze);
        await _context.SaveChangesAsync();

        return Ok($"Maze '{mazeName}' generated with {rows} rows and {columns} columns.");
    }
}