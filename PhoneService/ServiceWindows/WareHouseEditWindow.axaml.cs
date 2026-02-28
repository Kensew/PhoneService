using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using PhoneService.Classes;
using System;
using System.Linq;

namespace PhoneService
{
    public partial class WareHouseEditWindow : Window
    {
        private WareHouse wareHouse;

        public WareHouseEditWindow(WareHouse wareHouse)
        {
            InitializeComponent();
            this.wareHouse = wareHouse;

            // чтобы заголовок был нормальный, подстрахуемся
            var sp = wareHouse.SparePart;
            if (sp == null)
            {
                sp = App.Database.SpareParts.FirstOrDefault(x => x.Id == wareHouse.SparePartId);
            }

            HeaderTB.Text = sp == null ? "Склад" : $"Склад: {sp.Name}";

            QtyTBX.Text = wareHouse.Qty.ToString();
            MinQtyTBX.Text = wareHouse.MinQty.ToString();
            LocationTBX.Text = wareHouse.Location;
            AvgPriceTBX.Text = wareHouse.AvgPurchasePrice.ToString();
        }

        private void SaveBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (int.TryParse(QtyTBX.Text, out var q))
                wareHouse.Qty = q;

            if (int.TryParse(MinQtyTBX.Text, out var m))
                wareHouse.MinQty = m;

            wareHouse.Location = LocationTBX.Text;

            if (decimal.TryParse(AvgPriceTBX.Text, out var a))
                wareHouse.AvgPurchasePrice = a;

            App.Database.Update(wareHouse);
            App.Database.SaveChanges();

            Close();
        }
    }
}