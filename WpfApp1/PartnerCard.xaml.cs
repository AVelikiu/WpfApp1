using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfApp1.model;

namespace WpfApp1
{
    public partial class PartnerCard : UserControl
    {
        public Partner Model { get; }

        public PartnerCard(Partner partner)
        {
            InitializeComponent();
            Model = partner;

            this.MouseLeftButtonDown += CardClick;
        }

        private void CardClick(object sender, MouseButtonEventArgs e)
        {
            AddEditPartnerWindow editWindow = new AddEditPartnerWindow(Model);
            editWindow.Owner = Application.Current.MainWindow;

            editWindow.PartnerSaved += ((MainWindow)Application.Current.MainWindow).RefreshList;

            editWindow.ShowDialog();
        }
        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            var win = new PartnerSalesHistory(Model);
            win.Owner = Application.Current.MainWindow;
            win.ShowDialog();
        }
    }
}
