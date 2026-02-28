using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class OrdersPage : UserControl
    {
        public OrdersPage()
        {
            InitializeComponent();
            ApplyRole();
            Refresh();
        }

        private void ApplyRole()
        {
            bool isAdmin = App.HasRole("Admin");
            bool isMaster = App.HasRole("Master");
            bool canWarehouse = App.HasRole("Admin", "Storekeeper");

            DeleteBTN.IsEnabled = isAdmin;
            ChangeStatusBTN.IsEnabled = isAdmin || isMaster;
            CreateOrderBTN.IsEnabled = true;

            WarehouseNavBTN.IsEnabled = canWarehouse;
        }

        private void Refresh()
        {
            var q = App.Database.Orders
                .Include(x => x.Device)
                .Include(x => x.Status)
                .Include(x => x.Master)
                .AsQueryable();

            if (App.HasRole("Client") && App.user != null)
            {
                q = q.Where(o => o.Device != null && o.Device.UserId == App.user.Id);
            }

            OrdersDataGrid.ItemsSource = q.ToList();
        }

        // остальная логика без изменений:
        private async void CreateOrderBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var parent = this.VisualRoot as Window;
            var w = new CreateOrderWindow();
            await w.ShowDialog(parent);
            Refresh();
        }

        private void OpenBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = OrdersDataGrid.SelectedItem as Order;
            if (selected == null) return;

            App.mainControl.Content = new OrderElementsPage(selected.Id);
        }

        private async void ChangeStatusBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = OrdersDataGrid.SelectedItem as Order;
            if (selected == null) return;

            var parent = this.VisualRoot as Window;
            var w = new ChangeStatusOrderWindow(selected.Id);
            await w.ShowDialog(parent);
            Refresh();
        }

        private void DeleteBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = OrdersDataGrid.SelectedItem as Order;
            if (selected == null) return;

            var works = App.Database.ListOfWorkByOrders.Where(x => x.OrderId == selected.Id).ToList();
            var parts = App.Database.OrderSpareParts.Where(x => x.OrderId == selected.Id).ToList();

            if (works.Count > 0) App.Database.ListOfWorkByOrders.RemoveRange(works);
            if (parts.Count > 0) App.Database.OrderSpareParts.RemoveRange(parts);

            var order = App.Database.Orders.FirstOrDefault(x => x.Id == selected.Id);
            if (order != null)
                App.Database.Orders.Remove(order);

            App.Database.SaveChanges();
            Refresh();
        }

        private void ToDevicesBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new DevicesPage();

        private void ToWorksBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new WorksPage();

        private void ToWarehouseBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new WarehouseNowPage();

        private void ToAuth(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new Auth();
    }
}