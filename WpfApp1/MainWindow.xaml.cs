using System.Linq;
using System.Windows;
using WpfApp1.model;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            RefreshList();
        }

        public void RefreshList()
        {
            PartnersPanel.Children.Clear();

            using (proEntities db = new proEntities())
            {
                var partners = db.Partner.ToList();

                foreach (var p in partners)
                {
                    PartnerCard card = new PartnerCard(p);

                    card.PartnerType.Text = p.PartnerType.partner_type + " | " + p.name;
                    card.DirectorName.Text = $"{p.Director.surname} {p.Director.name} {p.Director.patronymic}";
                    card.Phone.Text = "+7 " + p.phone;
                    card.Rating.Text = "Рейтинг: " + p.rating;

                    int totalSales = db.Sale
                        .Where(s => s.partner_id == p.id)
                        .Sum(s => (int?)s.quantity) ?? 0;

                    card.Discount.Text = GetDiscount(totalSales) + "%";

                    PartnersPanel.Children.Add(card);
                }
            }
        }

        private int GetDiscount(int sum)
        {
            if (sum < 10000) return 0;
            if (sum < 50000) return 5;
            if (sum < 300000) return 10;
            return 15;
        }

        private void AddPartner_Click(object sender, RoutedEventArgs e)
        {
            AddEditPartnerWindow w = new AddEditPartnerWindow();
            w.Owner = this;

            w.PartnerSaved += RefreshList;
            w.ShowDialog();
        }
    }
}
