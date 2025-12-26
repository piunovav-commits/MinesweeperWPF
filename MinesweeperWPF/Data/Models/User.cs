using System;
using System.Collections.Generic;

namespace MinesweeperWPF.Data.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public List<GameRecord> GameRecords { get; set; } = new List<GameRecord>();
    }
}