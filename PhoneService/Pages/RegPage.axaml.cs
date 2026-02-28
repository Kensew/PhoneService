using Avalonia.Controls;
using PhoneService.Classes;
using System.Linq;
using System.Text.RegularExpressions;

namespace PhoneService
{
    public partial class RegPage : UserControl
    {
        public RegPage()
        {
            InitializeComponent();
        }

        private void Register(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ErrorTB.Text = "";

            string login = LoginBC.Text?.Trim() ?? "";
            string password = PasswordBC.Text ?? "";

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ErrorTB.Text = "Заполните логин и пароль";
                return;
            }

            var hasNumber = new Regex(@"[0-9]+");
            var hasUpperChar = new Regex(@"[A-Z]+");
            var hasMinimum8Chars = new Regex(@".{8,}");

            var isValidated =
                hasNumber.IsMatch(password) &&
                hasUpperChar.IsMatch(password) &&
                hasMinimum8Chars.IsMatch(password);

            if (!isValidated)
            {
                ErrorTB.Text = "Пароль: >=8, цифра и заглавная буква";
                return;
            }

            bool exists = App.Database.Users.Any(x => x.Login == login);
            if (exists)
            {
                ErrorTB.Text = "Логин уже занят";
                return;
            }

            var clientRole = App.Database.Roles.FirstOrDefault(x => x.Name == "Client");
            if (clientRole == null)
            {
                ErrorTB.Text = "В БД нет роли 'Client'. Добавь её через SQL.";
                return;
            }

            User user = new User();
            user.FullName = NameBC.Text;
            user.Login = login;
            user.PasswordHash = password;   // как в твоём проекте
            user.RoleId = clientRole.Id;
            user.Role = clientRole;
            user.IsActive = true;

            App.Database.Add(user);
            App.Database.SaveChanges();

            App.user = user;
            App.mainControl.Content = new DevicesPage();
        }

        private void Back_to_authorization(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            App.mainControl.Content = new Auth();
        }
    }
}