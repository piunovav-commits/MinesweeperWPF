namespace MinesweeperWPF.Common
{
    public enum DifficultyLevel
    {
        Easy,
        Medium,
        Hard
    }

    public static class DifficultySettings
    {
        public static (int Rows, int Columns, int Mines) GetSettings(DifficultyLevel level)
        {
            return level switch
            {
                DifficultyLevel.Easy => (9, 9, 10),
                DifficultyLevel.Medium => (16, 16, 40),
                DifficultyLevel.Hard => (16, 30, 99),
                _ => (9, 9, 10)
            };
        }
    }
}