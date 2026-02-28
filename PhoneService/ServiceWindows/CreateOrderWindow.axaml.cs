using Avalonia.Controls;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class CreateOrderWindow : Window
    {
        public CreateOrderWindow()
        {
            InitializeComponent();

            if (App.HasRole("Client") && App.user != null)
            {
                DeviceCB.ItemsSource = App.Database.Devices
                    .Where(x => x.UserId == App.user.Id)
                    .ToList();

                MasterCB.IsEnabled = false;
            }
            else
            {
                DeviceCB.ItemsSource = App.Database.Devices.ToList();
                MasterCB.ItemsSource = App.Database.Users.ToList();
            }

            StatusCB.ItemsSource = App.Database.OrderStatuses.OrderBy(x => x.SortOrder).ToList();
        }

        private void CreateBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var device = DeviceCB.SelectedItem as Device;
            var status = StatusCB.SelectedItem as OrderStatus;
            var master = MasterCB.SelectedItem as User;

            if (device == null || status == null) return;

            Order order = new Order();
            order.DeviceId = device.Id;
            order.StatusId = status.Id;

            // Client не назначает мастера
            if (!App.HasRole("Client"))
                order.MasterId = master?.Id;

            order.ProblemDescription = ProblemTBX.Text;

            order.LaborTotal = 0m;
            order.PartsTotal = 0m;
            order.Total = 0m;

            App.Database.Add(order);
            App.Database.SaveChanges();

            Close();
        }
    }
}