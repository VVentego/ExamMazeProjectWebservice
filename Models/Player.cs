using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamMazeProjectWebservice.Models
{
    public class Player
    {

        [Key]
        public int PlayerId { get; set; }  // PK

        [MaxLength(30)]
        [Key]
        [Required]
        public string Name { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } // For concurrency

        public ICollection<GameSession> Sessions { get; set; }
    }
}
