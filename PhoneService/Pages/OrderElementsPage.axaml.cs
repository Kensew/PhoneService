using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class OrderElementsPage : UserControl
    {
        private int orderId;

        public OrderElementsPage(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;

            // проверка доступа: клиент только свои заказы
            if (App.HasRole("Client") && App.user != null)
            {
                var orderCheck = App.Database.Orders
                    .Include(x => x.Device)
                    .FirstOrDefault(x => x.Id == orderId);

                if (orderCheck?.Device == null || orderCheck.Device.UserId != App.user.Id)
                {
                    App.mainControl.Content = new OrdersPage();
                    return;
                }
            }

            ApplyRole();
            Refresh();
        }

        private void ApplyRole()
        {
            bool isClient = App.HasRole("Client");
            bool isAdmin = App.HasRole("Admin");
            bool isMaster = App.HasRole("Master");
            bool canWarehouse = App.HasRole("Admin", "Storekeeper");

            ChangeStatusBTN.IsEnabled = isAdmin || isMaster;
            DeletePartBTN.IsEnabled = !isClient;
            AddPartBTN.IsEnabled = true;

            WarehouseNavBTN.IsEnabled = canWarehouse;
        }

        private void Refresh()
        {
            var order = App.Database.Orders
                .Include(x => x.Device)
                .Include(x => x.Status)
                .Include(x => x.Master)
                .FirstOrDefault(x => x.Id == orderId);

            if (order == null) return;

            HeaderTB.Text = $"Заказ #{order.Id}";
            InfoTB.Text =
                $"Устройство: {order.Device?.Brand} {order.Device?.Model} | " +
                $"Статус: {order.Status?.Name} | " +
                $"Работы: {order.LaborTotal} | Запчасти: {order.PartsTotal} | Итого: {order.Total}";

            WorksGrid.ItemsSource = App.Database.ListOfWorkByOrders
                .Include(x => x.Work)
                .Where(x => x.OrderId == orderId)
                .ToList();

            PartsGrid.ItemsSource = App.Database.OrderSpareParts
                .Include(x => x.SparePart)
                .Where(x => x.OrderId == orderId)
                .ToList();
        }

        private void BackBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            App.mainControl.Content = new OrdersPage();
        }

        private void ToBasketBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            App.mainControl.Content = new BasketWorksPage(orderId);
        }

        private async void AddPartBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var parent = this.VisualRoot as Window;
            var w = new AddPartToOrderWindow(orderId);
            await w.ShowDialog(parent);
            Refresh();
        }

        private void DeletePartBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = PartsGrid.SelectedItem as OrderSparePart;
            if (selected == null) return;

            if (selected.FromStock)
            {
                var wh = App.Database.WareHouses.FirstOrDefault(x => x.SparePartId == selected.SparePartId);
                if (wh != null)
                {
                    wh.Qty += selected.Qty;
                    App.Database.Update(wh);
                }
            }

            var item = App.Database.OrderSpareParts.FirstOrDefault(x => x.Id == selected.Id);
            if (item != null)
                App.Database.OrderSpareParts.Remove(item);

            App.Database.SaveChanges();
            RecalcTotals(orderId);
            Refresh();
        }

        private async void ChangeStatusBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var parent = this.VisualRoot as Window;
            var w = new ChangeStatusOrderWindow(orderId);
            await w.ShowDialog(parent);
            Refresh();
        }

        private void RecalcTotals(int orderId)
        {
            // ВАЖНО: без DefaultIfEmpty — иначе Npgsql/EF может не перевести в SQL
            var labor = App.Database.ListOfWorkByOrders
                .Where(x => x.OrderId == orderId)
                .Sum(x => (decimal?)x.LineTotal) ?? 0m;

            var parts = App.Database.OrderSpareParts
                .Where(x => x.OrderId == orderId)
                .Sum(x => (decimal?)x.LineTotal) ?? 0m;

            var order = App.Database.Orders.FirstOrDefault(x => x.Id == orderId);
            if (order == null) return;

            order.LaborTotal = labor;
            order.PartsTotal = parts;
            order.Total = labor + parts;

            App.Database.Update(order);
            App.Database.SaveChanges();
        }

        private void ToDevicesBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new DevicesPage();

        private void ToWorksBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new WorksPage();

        private void ToOrdersBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new OrdersPage();

        private void ToWarehouseBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new WarehouseNowPage();

        private void ToAuth(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new Auth();
    }
}