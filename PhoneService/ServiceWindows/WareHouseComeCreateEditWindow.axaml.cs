using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class WareHouseComeCreateEditWindow : Window
    {
        private WareHouseCome come;

        public WareHouseComeCreateEditWindow()
        {
            InitializeComponent();
            SupplierCB.ItemsSource = App.Database.Suppliers.AsNoTracking().ToList();
            come = new WareHouseCome();
            TotalTB.Text = "Сумма: 0";
            RefreshItems();
        }

        public WareHouseComeCreateEditWindow(int comeId)
        {
            InitializeComponent();
            SupplierCB.ItemsSource = App.Database.Suppliers.AsNoTracking().ToList();

            come = App.Database.WareHouseComes
                .AsNoTracking()
                .Include(x => x.Supplier)
                .FirstOrDefault(x => x.Id == comeId) ?? new WareHouseCome();

            if (come.Id != 0)
            {
                DocTBX.Text = come.DocumentNumber;
                CommentTBX.Text = come.Comment;

                var supplier = App.Database.Suppliers.AsNoTracking().FirstOrDefault(x => x.Id == come.SupplierId);
                if (supplier != null) SupplierCB.SelectedItem = supplier;
            }

            RefreshItems();
            RecalcTotalLabel();
        }

        private void RefreshItems()
        {
            if (come.Id == 0)
            {
                ItemsGrid.ItemsSource = null;
                return;
            }

            ItemsGrid.ItemsSource = App.Database.WareHouseComeElements
                .AsNoTracking()
                .Include(x => x.SparePart)
                .Where(x => x.WareHouseComeId == come.Id)
                .ToList();
        }

        private void RecalcTotalLabel()
        {
            if (come.Id == 0)
            {
                TotalTB.Text = "Сумма: 0";
                return;
            }

            var total = App.Database.WareHouseComeElements
                .AsNoTracking()
                .Where(x => x.WareHouseComeId == come.Id)
                .Sum(x => (decimal?)x.LineTotal) ?? 0m;

            TotalTB.Text = $"Сумма: {total}";
        }

        private void UpdateComeTotal()
        {
            if (come.Id == 0) return;

            var total = App.Database.WareHouseComeElements
                .AsNoTracking()
                .Where(x => x.WareHouseComeId == come.Id)
                .Sum(x => (decimal?)x.LineTotal) ?? 0m;

            var dbCome = App.Database.WareHouseComes.FirstOrDefault(x => x.Id == come.Id);
            if (dbCome == null) return;

            dbCome.Total = total;
            App.Database.Update(dbCome);
            App.Database.SaveChanges();

            App.Database.ChangeTracker.Clear();
        }

        private async void AddItemBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            // Если приход новый — создаём его в БД, чтобы был Id
            if (come.Id == 0)
            {
                var supplier = SupplierCB.SelectedItem as Supplier;
                if (supplier == null) return;

                var newCome = new WareHouseCome();
                newCome.SupplierId = supplier.Id;
                newCome.DocumentNumber = DocTBX.Text;
                newCome.Comment = CommentTBX.Text;
                newCome.Total = 0m;

                App.Database.Add(newCome);
                App.Database.SaveChanges();

                // перекидываем локальную переменную на созданный приход
                come = newCome;

                App.Database.ChangeTracker.Clear();
            }

            var parent = this;
            var w = new WareHouseComeAddItemWindow(come.Id);
            await w.ShowDialog(parent);

            RefreshItems();
            UpdateComeTotal();
            RecalcTotalLabel();
        }

        private void DeleteItemBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (come.Id == 0) return;

            var selected = ItemsGrid.SelectedItem as WareHouseComeElement;
            if (selected == null) return;

            // 1) откат остатков
            var wh = App.Database.WareHouses.FirstOrDefault(x => x.SparePartId == selected.SparePartId);
            if (wh != null)
            {
                wh.Qty -= selected.Qty;
                if (wh.Qty < 0) wh.Qty = 0;
                App.Database.Update(wh);
            }

            // 2) удаляем элемент по Id (не используем трекнутый экземпляр)
            var el = App.Database.WareHouseComeElements.FirstOrDefault(x => x.Id == selected.Id);
            if (el != null)
                App.Database.WareHouseComeElements.Remove(el);

            App.Database.SaveChanges();
            App.Database.ChangeTracker.Clear();

            RefreshItems();
            UpdateComeTotal();
            RecalcTotalLabel();
        }

        private void SaveBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var supplier = SupplierCB.SelectedItem as Supplier;
            if (supplier == null) return;

            if (come.Id == 0)
            {
                var newCome = new WareHouseCome();
                newCome.SupplierId = supplier.Id;
                newCome.DocumentNumber = DocTBX.Text;
                newCome.Comment = CommentTBX.Text;
                newCome.Total = 0m;

                App.Database.Add(newCome);
                App.Database.SaveChanges();

                come = newCome;
            }
            else
            {
                var dbCome = App.Database.WareHouseComes.FirstOrDefault(x => x.Id == come.Id);
                if (dbCome == null) return;

                dbCome.SupplierId = supplier.Id;
                dbCome.DocumentNumber = DocTBX.Text;
                dbCome.Comment = CommentTBX.Text;

                App.Database.Update(dbCome);
                App.Database.SaveChanges();
            }

            App.Database.ChangeTracker.Clear();

            UpdateComeTotal();
            RecalcTotalLabel();
        }

        private void CloseBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => Close();
    }
}