using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class WarehouseComePage : UserControl
    {
        public WarehouseComePage()
        {
            InitializeComponent();
            ApplyRole();
            Refresh();
        }

        private void ApplyRole()
        {
            bool canManage = App.HasRole("Admin", "Storekeeper");

            CreateComeBTN.IsEnabled = canManage;
            OpenEditBTN.IsEnabled = canManage;
            DeleteComeBTN.IsEnabled = canManage;
        }

        private void Refresh()
        {
            ComeGrid.ItemsSource = App.Database.WareHouseComes
                .Include(x => x.Supplier)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();
        }

        private void RefreshBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => Refresh();

        private void ToWarehouseNowBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new WarehouseNowPage();

        private async void CreateComeBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var parent = this.VisualRoot as Window;
            var w = new WareHouseComeCreateEditWindow();
            await w.ShowDialog(parent);
            Refresh();
        }

        private async void OpenEditBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = ComeGrid.SelectedItem as WareHouseCome;
            if (selected == null) return;

            var parent = this.VisualRoot as Window;
            var w = new WareHouseComeCreateEditWindow(selected.Id);
            await w.ShowDialog(parent);
            Refresh();
        }

        private void DeleteComeBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = ComeGrid.SelectedItem as WareHouseCome;
            if (selected == null) return;

            var elements = App.Database.WareHouseComeElements
                .Where(x => x.WareHouseComeId == selected.Id)
                .ToList();

            if (elements.Count > 0)
            {
                foreach (var el in elements)
                {
                    var wh = App.Database.WareHouses.FirstOrDefault(x => x.SparePartId == el.SparePartId);
                    if (wh != null)
                    {
                        wh.Qty -= el.Qty;
                        if (wh.Qty < 0) wh.Qty = 0;
                        App.Database.Update(wh);
                    }
                }

                App.Database.WareHouseComeElements.RemoveRange(elements);
            }

            var come = App.Database.WareHouseComes.FirstOrDefault(x => x.Id == selected.Id);
            if (come != null)
                App.Database.WareHouseComes.Remove(come);

            App.Database.SaveChanges();
            Refresh();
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