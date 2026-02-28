using Avalonia.Controls;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class WorksPage : UserControl
    {
        public WorksPage()
        {
            InitializeComponent();
            ApplyRole();
            Refresh();
        }

        private void ApplyRole()
        {
            bool isAdmin = App.HasRole("Admin");
            bool canWarehouse = App.HasRole("Admin", "Storekeeper");

            CreateEditBTN.IsEnabled = isAdmin;
            DeleteBTN.IsEnabled = isAdmin;

            WarehouseNavBTN.IsEnabled = canWarehouse;
        }

        private void Refresh()
        {
            WorkDataGrid.ItemsSource = App.Database.Works.ToList();
        }

        private async void CreateEditBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = WorkDataGrid.SelectedItem as Work;
            var parent = this.VisualRoot as Window;

            if (selected == null)
            {
                var w = new WorkCreateEditWindow();
                await w.ShowDialog(parent);
                Refresh();
                return;
            }

            var w2 = new WorkCreateEditWindow(selected);
            await w2.ShowDialog(parent);
            Refresh();
        }

        private void DeleteBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selected = WorkDataGrid.SelectedItem as Work;
            if (selected == null) return;

            App.Database.Works.Remove(selected);
            App.Database.SaveChanges();
            Refresh();
        }

        private void ToAuth(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new Auth();

        private void ToDevicesBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new DevicesPage();

        private void ToOrdersBTN(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new OrdersPage();

        private void ToWarehouseBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => App.mainControl.Content = new WarehouseNowPage();
    }
}