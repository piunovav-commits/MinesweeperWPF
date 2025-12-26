using MinesweeperWPF.Common;
using System;
using System.Windows;

namespace MinesweeperWPF
{
    public partial class MainWindow : Window
    {
        public event EventHandler LogoutRequested;

        public MainWindow()
        {
            InitializeComponent();
            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            if (LoginWindow.CurrentUser != null)
            {
                UserInfoText.Text = $"Игрок: {LoginWindow.CurrentUser.Username}";
            }
            else
            {
                UserInfoText.Text = "Гость";
            }
        }

        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            if (button == null) return;

            DifficultyLevel difficulty = DifficultyLevel.Easy;

            if (button.Name == "EasyButton")
                difficulty = DifficultyLevel.Easy;
            else if (button.Name == "MediumButton")
                difficulty = DifficultyLevel.Medium;
            else if (button.Name == "HardButton")
                difficulty = DifficultyLevel.Hard;

            StartGame(difficulty);
        }

        private void StartGame(DifficultyLevel difficulty)
        {
            var gameWindow = new GameWindow(difficulty);
            gameWindow.Owner = this;
            this.Hide();
            gameWindow.ShowDialog();
            this.Show();
        }

        private void ShowRecords_Click(object sender, RoutedEventArgs e)
        {
            if (LoginWindow.CurrentUser == null)
            {
                MessageBox.Show("Пожалуйста, войдите в систему для просмотра рекордов!");
                return;
            }

            var recordsWindow = new RecordsWindow();
            recordsWindow.Owner = this;
            recordsWindow.ShowDialog();
        }

        private void ShowTopRecords_Click(object sender, RoutedEventArgs e)
        {
            var topRecordsWindow = new TopRecordsWindow();
            topRecordsWindow.Owner = this;
            topRecordsWindow.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow.CurrentUser = null;
            LogoutRequested?.Invoke(this, EventArgs.Empty);
            this.Close();
        }
    }
}