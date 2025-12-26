using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MinesweeperWPF.Data;
using MinesweeperWPF.Data.Models;

namespace MinesweeperWPF.Services
{
    public class DatabaseService
    {
        private readonly DatabaseContext _context;

        public DatabaseService()
        {
            _context = new DatabaseContext();
            _context.Database.EnsureCreated();
        }

        public bool RegisterUser(string username, string password)
        {
            if (_context.Users.Any(u => u.Username == username))
                return false;

            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password),
                RegistrationDate = DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();
            return true;
        }

        public User AuthenticateUser(string username, string password)
        {
            var passwordHash = HashPassword(password);
            return _context.Users
                .FirstOrDefault(u => u.Username == username && u.PasswordHash == passwordHash);
        }

        public void SaveGameRecord(GameRecord record)
        {
            _context.GameRecords.Add(record);
            _context.SaveChanges();
        }

        public List<GameRecord> GetUserRecords(int userId)
        {
            return _context.GameRecords
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.GameDate)
                .ToList();
        }

        public List<GameRecord> GetTopRecords(int count = 10)
        {
            return _context.GameRecords
                .Include(r => r.User)
                .Where(r => r.IsWin)
                .OrderBy(r => r.TimeInSeconds)
                .Take(count)
                .ToList();
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}