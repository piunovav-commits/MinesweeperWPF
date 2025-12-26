using Microsoft.EntityFrameworkCore;
using MinesweeperWPF.Data.Models;

namespace MinesweeperWPF.Data
{
    public class DatabaseContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<GameRecord> GameRecords { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=minesweeper.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<GameRecord>()
                .HasOne(g => g.User)
                .WithMany(u => u.GameRecords)
                .HasForeignKey(g => g.UserId);
        }
    }
}