using System.ComponentModel.DataAnnotations;

namespace ExamMazeProjectWebservice.Models
{
    public class GameSession
    {
        public string MazeName { get; set; }
        public Maze Maze { get; set; }

        public string PlayerName { get; set; }
        public Player Player { get; set; }
    }
}
