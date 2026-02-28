using Avalonia.Controls;
using PhoneService.Classes;
using System.Linq;

namespace PhoneService
{
    public partial class DeviceCreateEditWindow : Window
    {
        private Device device;

        public DeviceCreateEditWindow()
        {
            InitializeComponent();
            device = new Device();

            TypeCB.ItemsSource = App.Database.DeviceTypes.ToList();
        }

        public DeviceCreateEditWindow(Device device)
        {
            InitializeComponent();
            this.device = device;

            // Client может редактировать только своЄ
            if (App.HasRole("Client") && App.user != null)
            {
                if (device.UserId != App.user.Id)
                {
                    Close();
                    return;
                }
            }

            TypeCB.ItemsSource = App.Database.DeviceTypes.ToList();

            var currentType = App.Database.DeviceTypes.FirstOrDefault(x => x.Id == device.DeviceTypeId);
            if (currentType != null) TypeCB.SelectedItem = currentType;

            BrandTBX.Text = device.Brand;
            ModelTBX.Text = device.Model;
            SerialTBX.Text = device.SerialNumber;
            ClientNameTBX.Text = device.ClientName;
            ClientPhoneTBX.Text = device.ClientPhone;
            NotesTBX.Text = device.Notes;
        }

        private void SaveBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var selectedType = TypeCB.SelectedItem as DeviceType;
            if (selectedType != null)
                device.DeviceTypeId = selectedType.Id;

            device.Brand = BrandTBX.Text;
            device.Model = ModelTBX.Text;
            device.SerialNumber = SerialTBX.Text;
            device.ClientName = ClientNameTBX.Text;
            device.ClientPhone = ClientPhoneTBX.Text;
            device.Notes = NotesTBX.Text;

            // NEW: если создаЄт клиент Ч устройство его
            if (device.Id == 0 && App.HasRole("Client") && App.user != null)
            {
                device.UserId = App.user.Id;
            }

            if (device.Id == 0)
                App.Database.Add(device);
            else
                App.Database.Update(device);

            App.Database.SaveChanges();
            Close();
        }
    }
}