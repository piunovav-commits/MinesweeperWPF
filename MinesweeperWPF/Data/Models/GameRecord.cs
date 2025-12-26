using System;

namespace MinesweeperWPF.Data.Models
{
    public class GameRecord
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public DateTime GameDate { get; set; }
        public string Difficulty { get; set; } = string.Empty;
        public int TimeInSeconds { get; set; }
        public bool IsWin { get; set; }
        public int Score { get; set; }
    }
}