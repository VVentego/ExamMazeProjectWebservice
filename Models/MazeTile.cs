using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ExamMazeProjectWebservice.Models
{
    public class MazeTile
    {
        [Required]
        public int RowIndex { get; set; }

        [Required]
        public int ColumnIndex { get; set; }

        [Required]
        [MaxLength(1)]
        public required string TileType { get; set; } // Only 'W' or 'T'

        // FK
        [Required]
        public string? MazeName { get; set; }

        [ForeignKey("MazeName")]
        public required Maze Maze { get; set; }
    }
}
