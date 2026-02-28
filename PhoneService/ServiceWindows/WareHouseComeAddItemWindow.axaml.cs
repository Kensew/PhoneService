using Avalonia.Controls;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class WareHouseComeAddItemWindow : Window
    {
        private int comeId;

        public WareHouseComeAddItemWindow(int comeId)
        {
            InitializeComponent();
            this.comeId = comeId;

            SparePartCB.ItemsSource = App.Database.SpareParts
                .Where(x => x.IsArchived == false)
                .OrderBy(x => x.Name)
                .ToList();
        }

        private void AddBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var sp = SparePartCB.SelectedItem as SparePart;
            if (sp == null) return;

            int qty = 1;
            decimal purchase = 0m;

            int.TryParse(QtyTBX.Text, out qty);
            decimal.TryParse(PurchaseTBX.Text, out purchase);

            if (qty <= 0) qty = 1;
            if (purchase < 0) purchase = 0m;

            // создаём строку прихода (Id не трогаем, БД сама выдаст)
            var el = new WareHouseComeElement();
            el.WareHouseComeId = comeId;
            el.SparePartId = sp.Id;
            el.Qty = qty;
            el.PurchasePrice = purchase;
            el.LineTotal = qty * purchase;

            App.Database.Add(el);

            // обновляем склад
            var wh = App.Database.WareHouses.FirstOrDefault(x => x.SparePartId == sp.Id);
            if (wh == null)
            {
                wh = new WareHouse();
                wh.SparePartId = sp.Id;
                wh.Qty = 0;
                wh.MinQty = 0;
                wh.Location = "";
                wh.AvgPurchasePrice = 0m;
                App.Database.Add(wh);
                App.Database.SaveChanges();
                App.Database.ChangeTracker.Clear();

                // забираем заново (чтобы точно без конфликтов трекинга)
                wh = App.Database.WareHouses.FirstOrDefault(x => x.SparePartId == sp.Id);
                if (wh == null) return;
            }

            int oldQty = wh.Qty;
            decimal oldAvg = wh.AvgPurchasePrice;

            int newQty = oldQty + qty;
            decimal newAvg = oldAvg;

            if (newQty > 0)
                newAvg = ((oldAvg * oldQty) + (purchase * qty)) / newQty;

            wh.Qty = newQty;
            wh.AvgPurchasePrice = newAvg;

            App.Database.Update(wh);

            App.Database.SaveChanges();
            App.Database.ChangeTracker.Clear();

            Close();
        }
    }
}