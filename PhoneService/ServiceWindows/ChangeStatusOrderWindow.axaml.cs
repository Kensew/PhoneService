using Avalonia.Controls;
using PhoneService.Classes;
using System;
using System.Linq;

namespace PhoneService
{
    public partial class ChangeStatusOrderWindow : Window
    {
        private int orderId;

        public ChangeStatusOrderWindow(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;

            var statuses = App.Database.OrderStatuses.OrderBy(x => x.SortOrder).ToList();
            StatusCB.ItemsSource = statuses;

            var order = App.Database.Orders.FirstOrDefault(x => x.Id == orderId);
            if (order != null)
            {
                var current = statuses.FirstOrDefault(x => x.Id == order.StatusId);
                if (current != null) StatusCB.SelectedItem = current;
            }
        }

        private void SaveBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var status = StatusCB.SelectedItem as OrderStatus;
            if (status == null) return;

            var order = App.Database.Orders.FirstOrDefault(x => x.Id == orderId);
            if (order == null) return;

            order.StatusId = status.Id;

            if (status.IsFinal && order.ClosedAt == null)
            {
                order.ClosedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            }

            App.Database.Update(order);
            App.Database.SaveChanges();

            Close();
        }
    }
}