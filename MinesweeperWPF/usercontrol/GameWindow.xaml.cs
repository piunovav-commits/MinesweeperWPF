using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using MinesweeperWPF.Common;
using MinesweeperWPF.Data.Models;
using MinesweeperWPF.Services;

namespace MinesweeperWPF
{
    public partial class GameWindow : Window
    {
        private DifficultyLevel _difficulty;
        private Button[,] _buttons = null!;
        private bool[,] _mines = null!;
        private bool[,] _revealed = null!;
        private bool[,] _flagged = null!;
        private int _rows, _cols, _totalMines;
        private int _remainingMines;
        private int _seconds;
        private DispatcherTimer _timer = null!;
        private bool _gameStarted;
        private bool _gameOver;

        public GameWindow(DifficultyLevel difficulty)
        {
            InitializeComponent();
            _difficulty = difficulty;
            InitializeGame();
        }

        private void InitializeGame()
        {
            (_rows, _cols, _totalMines) = DifficultySettings.GetSettings(_difficulty);
            _remainingMines = _totalMines;
            _seconds = 0;
            _gameStarted = false;
            _gameOver = false;

            // Настройка сетки
            GameGrid.Rows = _rows;
            GameGrid.Columns = _cols;

            // Инициализация массивов
            _buttons = new Button[_rows, _cols];
            _mines = new bool[_rows, _cols];
            _revealed = new bool[_rows, _cols];
            _flagged = new bool[_rows, _cols];

            // Очистка сетки
            GameGrid.Children.Clear();

            // Создание кнопок
            for (int row = 0; row < _rows; row++)
            {
                for (int col = 0; col < _cols; col++)
                {
                    var button = new Button
                    {
                        Width = 30,
                        Height = 30,
                        Margin = new Thickness(1),
                        FontWeight = FontWeights.Bold,
                        FontSize = 14,
                        Tag = new Tuple<int, int>(row, col)
                    };

                    button.Click += Cell_Click;
                    button.PreviewMouseRightButtonDown += Cell_RightClick;

                    _buttons[row, col] = button;
                    GameGrid.Children.Add(button);
                }
            }

            // Настройка таймера
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            UpdateDisplay();
        }

        private void PlaceMines(int firstRow, int firstCol)
        {
            var random = new Random();
            int minesPlaced = 0;

            while (minesPlaced < _totalMines)
            {
                int row = random.Next(_rows);
                int col = random.Next(_cols);

                // Не ставим мину в первую нажатую клетку и вокруг нее
                if (Math.Abs(row - firstRow) <= 1 && Math.Abs(col - firstCol) <= 1)
                    continue;

                if (!_mines[row, col])
                {
                    _mines[row, col] = true;
                    minesPlaced++;
                }
            }

            _gameStarted = true;
        }

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            if (_gameOver) return;

            var button = (Button)sender;
            var (row, col) = (Tuple<int, int>)button.Tag;

            if (_flagged[row, col]) return;

            if (!_gameStarted)
            {
                PlaceMines(row, col);
            }

            if (_mines[row, col])
            {
                // Игрок наступил на мину
                button.Content = "💥";
                button.Background = System.Windows.Media.Brushes.Red;
                GameOver(false);
                return;
            }

            RevealCell(row, col);
            CheckWin();
        }

        private void Cell_RightClick(object sender, MouseButtonEventArgs e)
        {
            if (_gameOver || !_gameStarted) return;

            var button = (Button)sender;
            var (row, col) = (Tuple<int, int>)button.Tag;

            if (_revealed[row, col]) return;

            _flagged[row, col] = !_flagged[row, col];

            if (_flagged[row, col])
            {
                button.Content = "🚩";
                _remainingMines--;
            }
            else
            {
                button.Content = "";
                _remainingMines++;
            }

            UpdateDisplay();
            e.Handled = true;
        }

        private void RevealCell(int row, int col)
        {
            if (row < 0 || row >= _rows || col < 0 || col >= _cols) return;
            if (_revealed[row, col] || _flagged[row, col]) return;

            _revealed[row, col] = true;
            var button = _buttons[row, col];
            button.IsEnabled = false;

            int mineCount = CountAdjacentMines(row, col);

            if (mineCount > 0)
            {
                button.Content = mineCount;
                button.Foreground = GetNumberColor(mineCount);
            }
            else
            {
                // Раскрываем соседние клетки
                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        if (i == 0 && j == 0) continue;
                        RevealCell(row + i, col + j);
                    }
                }
            }
        }

        private int CountAdjacentMines(int row, int col)
        {
            int count = 0;
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    int newRow = row + i;
                    int newCol = col + j;

                    if (newRow >= 0 && newRow < _rows && newCol >= 0 && newCol < _cols)
                    {
                        if (_mines[newRow, newCol]) count++;
                    }
                }
            }
            return count;
        }

        private System.Windows.Media.Brush GetNumberColor(int number)
        {
            return number switch
            {
                1 => System.Windows.Media.Brushes.Blue,
                2 => System.Windows.Media.Brushes.Green,
                3 => System.Windows.Media.Brushes.Red,
                4 => System.Windows.Media.Brushes.DarkBlue,
                5 => System.Windows.Media.Brushes.DarkRed,
                6 => System.Windows.Media.Brushes.DarkCyan,
                7 => System.Windows.Media.Brushes.Black,
                8 => System.Windows.Media.Brushes.Gray,
                _ => System.Windows.Media.Brushes.Black
            };
        }

        private void CheckWin()
        {
            int revealedCount = 0;
            for (int row = 0; row < _rows; row++)
            {
                for (int col = 0; col < _cols; col++)
                {
                    if (_revealed[row, col] || _mines[row, col]) revealedCount++;
                }
            }

            if (revealedCount == _rows * _cols)
            {
                GameOver(true);
            }
        }

        private void GameOver(bool win)
        {
            _gameOver = true;
            _timer.Stop();

            if (win)
            {
                MessageBox.Show($"Поздравляем! Вы победили!\nВремя: {_seconds} секунд", "Победа!");

                // Сохраняем результат
                if (LoginWindow.CurrentUser != null)
                {
                    var record = new GameRecord
                    {
                        UserId = LoginWindow.CurrentUser.Id,
                        GameDate = DateTime.Now,
                        Difficulty = _difficulty.ToString(),
                        TimeInSeconds = _seconds,
                        IsWin = true,
                        Score = CalculateScore()
                    };

                    var dbService = new DatabaseService();
                    dbService.SaveGameRecord(record);
                }
            }
            else
            {
                MessageBox.Show("Вы проиграли!", "Поражение");
                // Показываем все мины
                for (int row = 0; row < _rows; row++)
                {
                    for (int col = 0; col < _cols; col++)
                    {
                        if (_mines[row, col] && !_flagged[row, col])
                        {
                            _buttons[row, col].Content = "💣";
                            _buttons[row, col].Background = System.Windows.Media.Brushes.LightGray;
                        }
                    }
                }
            }
        }

        private int CalculateScore()
        {
            int baseScore = 1000;
            int difficultyMultiplier = _difficulty switch
            {
                DifficultyLevel.Easy => 1,
                DifficultyLevel.Medium => 3,
                DifficultyLevel.Hard => 5,
                _ => 1
            };

            int timePenalty = _seconds * 2;
            return Math.Max(0, (baseScore * difficultyMultiplier) - timePenalty);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _seconds++;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            MinesCountText.Text = $"Мин: {_remainingMines}";
            TimeText.Text = $"Время: {_seconds}";
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            InitializeGame();
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}