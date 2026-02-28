using Avalonia.Controls;

namespace PhoneService
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            App.mainControl = mainControl;
            App.mainControl.Content = new Auth();
        }
    }
}