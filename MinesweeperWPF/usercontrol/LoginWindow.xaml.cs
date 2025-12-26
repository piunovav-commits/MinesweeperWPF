using System;
using System.Windows;
using System.Windows.Input;
using MinesweeperWPF.Data.Models;
using MinesweeperWPF.Services;

namespace MinesweeperWPF
{
    public partial class LoginWindow : Window
    {
        private readonly DatabaseService _dbService = new DatabaseService();
        public static User CurrentUser { get; set; }

        public event EventHandler LoginSuccessful;

        public LoginWindow()
        {
            InitializeComponent();

            // Обработка нажатия Enter
            UsernameTextBox.KeyDown += TextBox_KeyDown;
            PasswordTextBox.KeyDown += TextBox_KeyDown;
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (sender == UsernameTextBox)
                {
                    PasswordTextBox.Focus();
                }
                else if (sender == PasswordTextBox)
                {
                    LoginButton_Click(sender, e);
                }
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordTextBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageTextBlock.Text = "Введите логин и пароль";
                return;
            }

            var user = _dbService.AuthenticateUser(username, password);
            if (user != null)
            {
                CurrentUser = user;
                LoginSuccessful?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageTextBlock.Text = "Неверный логин или пароль";
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordTextBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageTextBlock.Text = "Введите логин и пароль";
                return;
            }

            if (password.Length < 4)
            {
                MessageTextBlock.Text = "Пароль должен быть не менее 4 символов";
                return;
            }

            if (_dbService.RegisterUser(username, password))
            {
                MessageTextBlock.Text = "Регистрация успешна! Теперь войдите.";
                MessageTextBlock.Foreground = System.Windows.Media.Brushes.Green;
            }
            else
            {
                MessageTextBlock.Text = "Пользователь уже существует";
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            // Если пользователь не вошел, закрываем приложение
            if (CurrentUser == null)
            {
                Application.Current.Shutdown();
            }
        }
    }
}