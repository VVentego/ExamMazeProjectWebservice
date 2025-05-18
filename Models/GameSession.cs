using System.ComponentModel.DataAnnotations;

namespace ExamMazeProjectWebservice.Models
{
    public class GameSession
    {
        public int MazeId { get; set; }
        public Maze Maze { get; set; }

        public int PlayerId { get; set; }
        public Player Player { get; set; }
    }
}
