using Avalonia.Controls;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class AddPartToOrderWindow : Window
    {
        private int orderId;

        public AddPartToOrderWindow(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;

            SparePartCB.ItemsSource = App.Database.SpareParts
                .Where(x => x.IsArchived == false)
                .OrderBy(x => x.Name)
                .ToList();

            // Client не должен списывать со склада
            if (App.HasRole("Client"))
            {
                FromStockCB.IsChecked = false;
                FromStockCB.IsEnabled = false;
                HintTB.Text = " лиент не может списывать со склада.";
            }
            else
            {
                HintTB.Text = "≈сли '—о склада' Ч количество спишетс€ со склада.";
            }
        }

        private void AddBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var sp = SparePartCB.SelectedItem as SparePart;
            if (sp == null) return;

            int qty = 1;
            decimal price = 0m;

            int.TryParse(QtyTBX.Text, out qty);
            decimal.TryParse(PriceTBX.Text, out price);

            if (qty <= 0) qty = 1;
            if (price < 0) price = 0m;

            bool fromStock = FromStockCB.IsChecked == true;

            // принудительно: client всегда FromStock=false
            if (App.HasRole("Client"))
                fromStock = false;

            if (fromStock)
            {
                var wh = App.Database.WareHouses.FirstOrDefault(x => x.SparePartId == sp.Id);
                if (wh == null) return;
                if (wh.Qty < qty) return;

                wh.Qty -= qty;
                App.Database.Update(wh);
            }

            var item = new OrderSparePart();
            item.OrderId = orderId;
            item.SparePartId = sp.Id;
            item.Qty = qty;
            item.UnitPrice = price;
            item.LineTotal = qty * price;
            item.FromStock = fromStock;

            App.Database.Add(item);
            App.Database.SaveChanges();

            RecalcTotals(orderId);
            Close();
        }

        private void RecalcTotals(int orderId)
        {
            // ¬ј∆Ќќ: без DefaultIfEmpty Ч иначе Npgsql/EF может не перевести в SQL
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
    }
}