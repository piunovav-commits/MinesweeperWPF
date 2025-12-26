using System;
using System.Windows;
using MinesweeperWPF.Services;

namespace MinesweeperWPF
{
    public partial class RecordsWindow : Window
    {
        public RecordsWindow()
        {
            InitializeComponent();
            LoadRecords();
        }

        private void LoadRecords()
        {
            try
            {
                if (LoginWindow.CurrentUser != null)
                {
                    var dbService = new DatabaseService();
                    var records = dbService.GetUserRecords(LoginWindow.CurrentUser.Id);
                    RecordsListView.ItemsSource = records;
                }
                else
                {
                    MessageBox.Show("Пользователь не авторизован", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки рекордов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}