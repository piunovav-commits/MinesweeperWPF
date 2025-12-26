using System;
using System.Windows;
using MinesweeperWPF.Services;

namespace MinesweeperWPF
{
    public partial class TopRecordsWindow : Window
    {
        public TopRecordsWindow()
        {
            InitializeComponent();
            LoadRecords();
        }

        private void LoadRecords()
        {
            try
            {
                var dbService = new DatabaseService();
                var records = dbService.GetTopRecords(20);
                RecordsListView.ItemsSource = records;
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