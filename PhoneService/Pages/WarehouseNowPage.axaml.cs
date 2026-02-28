using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class WarehouseNowPage : UserControl
    {
        public WarehouseNowPage()
        {
            InitializeComponent();
            ApplyRole();
            Refresh();
        }

        private void ApplyRole()
        {
            bool canManage = App.HasRole("Admin", "Storekeeper");

            ToComesBTN.IsEnabled = canManage;
            CreateSparePartBTN.IsEnabled = canManage;
            EditSparePartBTN.IsEnabled = canManage;
            EditWarehouseBTN.IsEnabled = canManage;
            DeleteSparePartBTN.IsEnabled = canManage;
        }

        private void Refresh()
        {
            WarehouseGrid.ItemsSource = App.Database.WareHouses
                .Include(x => x.SparePart)
                .ToList();
        }

        private void RefreshBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => Refresh();

        private void ToComesBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new WarehouseComePage();

        private async void CreateSparePartBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var parent = this.VisualRoot as Window;
            var w = new SparePartCreateEditWindow();
            await w.ShowDialog(parent);
            Refresh();
        }

        private async void EditSparePartBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = WarehouseGrid.SelectedItem as WareHouse;
            if (selected == null) return;

            var sp = App.Database.SpareParts.FirstOrDefault(x => x.Id == selected.SparePartId);
            if (sp == null) return;

            var parent = this.VisualRoot as Window;
            var w = new SparePartCreateEditWindow(sp);
            await w.ShowDialog(parent);
            Refresh();
        }

        private async void EditWarehouseBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = WarehouseGrid.SelectedItem as WareHouse;
            if (selected == null) return;

            var wh = App.Database.WareHouses
                .Include(x => x.SparePart)
                .FirstOrDefault(x => x.Id == selected.Id);

            if (wh == null) return;

            var parent = this.VisualRoot as Window;
            var w = new WareHouseEditWindow(wh);
            await w.ShowDialog(parent);
            Refresh();
        }

        private void DeleteSparePartBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = WarehouseGrid.SelectedItem as WareHouse;
            if (selected == null) return;

            var wh = App.Database.WareHouses.FirstOrDefault(x => x.Id == selected.Id);
            if (wh != null) App.Database.WareHouses.Remove(wh);

            var sp = App.Database.SpareParts.FirstOrDefault(x => x.Id == selected.SparePartId);
            if (sp != null) App.Database.SpareParts.Remove(sp);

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