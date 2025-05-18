using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamMazeProjectWebservice.Models
{
    public class Maze
    {
        [Key]
        public int MazeId { get; set; }  // PK

        [MaxLength(30)]
        [Required]
        public required string Name { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Timestamp]
        public required byte[] RowVersion { get; set; }  // For EF concurrency

        // Navigation
        public ICollection<MazeTile>? Tiles { get; set; }

        public required ICollection<GameSession> Sessions { get; set; }
    }
}
