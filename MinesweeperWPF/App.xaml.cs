using System.Windows;

namespace MinesweeperWPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Создаем базу данных если её нет
            using var context = new Data.DatabaseContext();
            context.Database.EnsureCreated();

            // Показываем окно входа
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}