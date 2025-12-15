using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp1.model;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для PartnerSalesHistory.xaml
    /// </summary>
    public partial class PartnerSalesHistory : Window
    {
        private readonly int _partnerId;
        public PartnerSalesHistory(Partner partner)
        {
            InitializeComponent();

            _partnerId = partner.id;
            HeaderText.Text = $"История продаж: {partner.name}";

            LoadSales();
        }

        private class SaleHistoryItem
        {
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public DateTime SaleDate { get; set; }
        }

        private void LoadSales()
        {
            try
            {
                using (var db = new proEntities())
                {
                    var data = (from s in db.Sale
                                join p in db.Product on s.product_id equals p.id
                                where s.partner_id == _partnerId
                                orderby s.sale_date descending
                                select new SaleHistoryItem
                                {
                                    ProductName = p.name,
                                    Quantity = s.quantity,
                                    SaleDate = s.sale_date
                                }).ToList();

                    SalesGrid.ItemsSource = data;

                    if (!data.Any())
                    {
                        MessageBox.Show(
                            "Для данного партнёра не найдено записей о продажах.",
                            "Информация",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке истории продаж:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}