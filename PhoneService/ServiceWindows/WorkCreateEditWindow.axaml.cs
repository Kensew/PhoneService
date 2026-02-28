using Avalonia.Controls;
using PhoneService.Classes;
using System;

namespace PhoneService
{
    public partial class WorkCreateEditWindow : Window
    {
        private Work work;

        public WorkCreateEditWindow()
        {
            InitializeComponent();
            work = new Work();
        }

        public WorkCreateEditWindow(Work work)
        {
            InitializeComponent();
            this.work = work;

            NameTBX.Text = work.Name;
            DescTBX.Text = work.Description;
            PriceTBX.Text = work.BasePrice.ToString();
            DurTBX.Text = work.DefaultDurationMinutes.ToString();
        }

        private void SaveBT(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            work.Name = NameTBX.Text;
            work.Description = DescTBX.Text;

            if (decimal.TryParse(PriceTBX.Text, out var p))
                work.BasePrice = p;

            if (int.TryParse(DurTBX.Text, out var d))
                work.DefaultDurationMinutes = d;

            if (work.Id == 0)
                App.Database.Add(work);
            else
                App.Database.Update(work);

            App.Database.SaveChanges();
            Close();
        }
    }
}