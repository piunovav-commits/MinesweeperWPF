using System.Windows;

namespace MinesweeperWPF
{
    public partial class App : Application
    {
        private LoginWindow _loginWindow;
        private MainWindow _mainWindow;

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Создаем базу данных если её нет
            using var context = new Data.DatabaseContext();
            context.Database.EnsureCreated();

            // Создаем окно входа и показываем его
            _loginWindow = new LoginWindow();
            _loginWindow.LoginSuccessful += OnLoginSuccessful;
            _loginWindow.Closed += OnLoginWindowClosed;
            _loginWindow.Show();
        }

        private void OnLoginSuccessful(object sender, System.EventArgs e)
        {
            // Скрываем окно входа
            _loginWindow.Hide();

            // Создаем главное окно
            _mainWindow = new MainWindow();
            _mainWindow.Closed += OnMainWindowClosed;
            _mainWindow.Show();
        }

        private void OnLoginWindowClosed(object sender, System.EventArgs e)
        {
            // Если окно входа закрыто, закрываем приложение
            if (_mainWindow == null || !_mainWindow.IsVisible)
            {
                Shutdown();
            }
        }

        private void OnMainWindowClosed(object sender, System.EventArgs e)
        {
            // Если главное окно закрыто, показываем окно входа
            if (_loginWindow != null && !_loginWindow.IsVisible)
            {
                _loginWindow.Show();
            }
        }
    }
}