using Avalonia.Controls;
using PhoneService.Classes;
using System;
using System.Linq;

namespace PhoneService
{
    public partial class AddInBasketWorksWindow : Window
    {
        private int orderId;

        public AddInBasketWorksWindow(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;

            WorkCB.ItemsSource = App.Database.Works.ToList();
        }

        private void AddBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var work = WorkCB.SelectedItem as Work;
            if (work == null) return;

            int qty = 1;
            decimal price = work.BasePrice;
            decimal discount = 0m;

            int.TryParse(QtyTBX.Text, out qty);
            decimal.TryParse(PriceTBX.Text, out price);
            decimal.TryParse(DiscountTBX.Text, out discount);

            if (qty <= 0) qty = 1;

            var item = new ListOfWorkByOrder();
            item.OrderId = orderId;
            item.WorkId = work.Id;

            // навигацию оставляем для отображения в гриде корзины
            item.Work = work;

            item.Qty = qty;
            item.UnitPrice = price;
            item.Discount = discount;
            item.LineTotal = (qty * price) - discount;

            App.ListOfWorkByOrders.Add(item);
            Close();
        }
    }
}