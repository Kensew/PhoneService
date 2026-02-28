using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class Auth : UserControl
    {
        public Auth()
        {
            InitializeComponent();
        }

        private void AuthBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ErrorTB.Text = "";

            string login = LoginBC.Text?.Trim() ?? "";
            string password = PasswordBC.Text ?? "";

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ErrorTB.Text = "Введите логин и пароль";
                return;
            }

            User user = App.Database.Users
                .Include(x => x.Role)
                .FirstOrDefault(x => x.Login == login && x.PasswordHash == password);

            if (user == null)
            {
                ErrorTB.Text = "Неверный логин или пароль";
                return;
            }

            if (!user.IsActive)
            {
                ErrorTB.Text = "Пользователь отключен";
                return;
            }

            App.user = user;

            // навигация без привязки к ID ролей
            // Client -> DevicesPage (как стартовая)
            App.mainControl.Content = new DevicesPage();
        }

        private void ToRegPage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            App.mainControl.Content = new RegPage();
        }
    }
}