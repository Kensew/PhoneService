using Avalonia.Controls;
using PhoneService.Classes;
using System;

namespace PhoneService
{
    public partial class SparePartCreateEditWindow : Window
    {
        private SparePart sparePart;

        public SparePartCreateEditWindow()
        {
            InitializeComponent();
            sparePart = new SparePart();
        }

        public SparePartCreateEditWindow(SparePart sparePart)
        {
            InitializeComponent();
            this.sparePart = sparePart;

            NameTBX.Text = sparePart.Name;
            PartNumberTBX.Text = sparePart.PartNumber;
            CompatTBX.Text = sparePart.Compatibility;
            SellPriceTBX.Text = sparePart.SellPrice.ToString();
            ArchivedCB.IsChecked = sparePart.IsArchived;
        }

        private void SaveBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            sparePart.Name = NameTBX.Text;
            sparePart.PartNumber = PartNumberTBX.Text;
            sparePart.Compatibility = CompatTBX.Text;

            if (decimal.TryParse(SellPriceTBX.Text, out var price))
                sparePart.SellPrice = price;

            sparePart.IsArchived = ArchivedCB.IsChecked == true;

            // если нова€ запчасть Ч создаЄм и складовую запись (Qty=0)
            if (sparePart.Id == 0)
            {
                App.Database.Add(sparePart);
                App.Database.SaveChanges();

                var wh = new WareHouse();
                wh.SparePartId = sparePart.Id;
                wh.Qty = 0;
                wh.MinQty = 0;
                wh.Location = "";
                wh.AvgPurchasePrice = 0m;

                App.Database.Add(wh);
                App.Database.SaveChanges();
            }
            else
            {
                App.Database.Update(sparePart);
                App.Database.SaveChanges();
            }

            Close();
        }
    }
}