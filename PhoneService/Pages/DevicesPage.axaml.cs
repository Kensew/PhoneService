using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class DevicesPage : UserControl
    {
        public DevicesPage()
        {
            InitializeComponent();
            ApplyRole();
            Refresh();
        }

        private void ApplyRole()
        {
            bool isClient = App.HasRole("Client");
            bool canWarehouse = App.HasRole("Admin", "Storekeeper");

            DeleteBTN.IsEnabled = !isClient;          // Client не удаляет
            WarehouseNavBTN.IsEnabled = canWarehouse; // склад только кладовщик/админ
        }

        private void Refresh()
        {
            ErrorTB.Text = "";

            var q = App.Database.Devices
                .Include(x => x.DeviceType)
                .AsQueryable();

            if (App.HasRole("Client") && App.user != null)
                q = q.Where(x => x.UserId == App.user.Id);

            DeviceDataGrid.ItemsSource = q.ToList();
        }
        private async void CreateEditBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ErrorTB.Text = "";

            var selected = DeviceDataGrid.SelectedItem as Device;
            var parent = this.VisualRoot as Window;

            // редактировать можно только своё (для Client)
            if (selected != null && App.HasRole("Client") && App.user != null)
            {
                if (selected.UserId != App.user.Id)
                {
                    ErrorTB.Text = "Клиент может редактировать только свои устройства.";
                    return;
                }
            }

            if (selected == null)
            {
                var w = new DeviceCreateEditWindow();
                await w.ShowDialog(parent);
                Refresh();
                return;
            }

            var w2 = new DeviceCreateEditWindow(selected);
            await w2.ShowDialog(parent);
            Refresh();
        }

        private void DeleteBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = DeviceDataGrid.SelectedItem as Device;
            if (selected == null) return;

            App.Database.Devices.Remove(selected);
            App.Database.SaveChanges();
            Refresh();
        }

        private void ToAuth(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new Auth();

        private void ToWorksBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new WorksPage();

        private void ToOrdersBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new OrdersPage();

        private void ToWarehouseBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new WarehouseNowPage();
    }
}