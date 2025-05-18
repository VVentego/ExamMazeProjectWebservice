using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ExamMazeProjectWebservice.Models
{
    public class MazeTile
    {
        [Key]
        public int MazeTileId { get; set; } // PK (could also use composite PK (MazeId + RowIndex + ColIndex) for stronger normalization)

        [Required]
        public int RowIndex { get; set; }

        [Required]
        public int ColumnIndex { get; set; }

        [Required]
        [MaxLength(1)]
        public required string TileType { get; set; } // Only 'W' or 'T'

        // FK
        public int MazeId { get; set; }

        [ForeignKey("MazeId")]
        public required Maze Maze { get; set; }
    }
}
