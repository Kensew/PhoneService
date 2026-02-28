using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PhoneService.Classes;
using PhoneService.Connection;
using System.Collections.Generic;
using System.Linq;

namespace PhoneService
{
    public partial class App : Application
    {
        public static Database Database = new Database();
        public static ContentControl mainControl { get; set; }
        public static List<ListOfWorkByOrder> ListOfWorkByOrders { get; set; } = new List<ListOfWorkByOrder>();
        public static User user { get; set; }

        public static string GetRoleName()
        {
            if (user == null) return "";
            if (user.Role != null && !string.IsNullOrWhiteSpace(user.Role.Name))
                return user.Role.Name;

            var role = Database.Roles.FirstOrDefault(x => x.Id == user.RoleId);
            return role?.Name ?? "";
        }

        public static bool HasRole(params string[] roles)
        {
            var rn = GetRoleName();
            return roles.Any(r => string.Equals(r, rn, System.StringComparison.OrdinalIgnoreCase));
        }

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this); // <- здесь и падает, если App.axaml не компилируетс€/не прив€зан
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.MainWindow = new MainWindow();

            base.OnFrameworkInitializationCompleted();
        }
    }
}