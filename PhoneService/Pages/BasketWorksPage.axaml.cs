using Avalonia.Controls;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class BasketWorksPage : UserControl
    {
        private int orderId;

        public BasketWorksPage(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
            Refresh();
        }

        private void Refresh()
        {
            BasketGrid.ItemsSource = App.ListOfWorkByOrders
                .Where(x => x.OrderId == orderId)
                .ToList();
        }

        private async void AddBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var parent = this.VisualRoot as Window;
            var w = new AddInBasketWorksWindow(orderId);
            await w.ShowDialog(parent);
            Refresh();
        }

        private void DeleteBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = BasketGrid.SelectedItem as ListOfWorkByOrder;
            if (selected == null) return;

            App.ListOfWorkByOrders.Remove(selected);
            Refresh();
        }

        private void SaveToDbBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var items = App.ListOfWorkByOrders.Where(x => x.OrderId == orderId).ToList();
            if (items.Count == 0) return;

            foreach (var it in items)
            {
                var dbItem = new ListOfWorkByOrder
                {
                    OrderId = it.OrderId,
                    WorkId = it.WorkId,
                    Qty = it.Qty,
                    UnitPrice = it.UnitPrice,
                    Discount = it.Discount,
                    LineTotal = it.LineTotal
                };
                App.Database.Add(dbItem);
            }

            App.Database.SaveChanges();

            App.ListOfWorkByOrders.RemoveAll(x => x.OrderId == orderId);

            RecalcTotals(orderId);
            Refresh();
        }

        private void RecalcTotals(int orderId)
        {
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

        private void BackBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            App.mainControl.Content = new OrderElementsPage(orderId);
        }

        private void ToDevicesBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new DevicesPage();

        private void ToWorksBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new WorksPage();

        private void ToOrdersBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new OrdersPage();

        private void ToAuth(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new Auth();
    }
}