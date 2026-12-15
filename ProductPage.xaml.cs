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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UP02._01
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        List<Product> ProdLst = new List<Product>();
        public ProductPage()
        {
            InitializeComponent();
            ProdLst = Core.context.Product.ToList();
            MainLV.ItemsSource = ProdLst;
            List<Supplier> lstSup = Core.context.Supplier.ToList();
            lstSup.Insert(0, new Supplier() 
            {   
                ID = 0,
                Name = "Все поставщики" 
            });
            CB_Filter.ItemsSource = lstSup;
            CB_Filter.SelectedIndex = 0;
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filter();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            Filter();
        }

        private void Filter()
        {
            List<Product> filter = ProdLst;
            string s = TB_Search.Text.ToLower();
            filter = filter.Where(f => f.info.ToLower().Contains(s) || f.Manufacturer.Name.ToLower().Contains(s) || f.Supplier.Name.ToLower().Contains(s)).ToList();
            if (CB_Filter.SelectedIndex != 0)
            {
                filter = filter.Where(i => i.Supplier.Name.Contains((CB_Filter.SelectedItem as Supplier).Name)).ToList();

            }
            switch (CB_Sort.SelectedIndex)
            {
                case 1:
                    filter = filter.OrderBy(f => f.newPrice).ToList();
                    break;
                case 2:
                    filter = filter.OrderByDescending(f => f.Amount).ToList();
                    break;

                case 3:
                    filter = filter.OrderBy(f => f.Amount).ToList();
                    break;

                case 4:
                    filter = filter.OrderByDescending(f => f.Discount).ToList();
                    break;

                case 5:
                    filter = filter.OrderBy(f => f.Discount).ToList();
                    break;

                case 0:
                    filter = filter.OrderByDescending(f => f.newPrice).ToList();
                    break;
            }
            MainLV.ItemsSource = null;
            MainLV.ItemsSource = filter;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditProductPage(null));
        }

        private void Button_ClickLB(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Product tovar = button.DataContext as Product;
            if (tovar != null)
            {
                NavigationService.Navigate(new EditProductPage(tovar));
            }
        }

        private void MainLV_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (UserInfo.curUser.RoleID == 1)
            {
                Product tovar = MainLV.SelectedItem as Product;
                if (tovar != null)
                {
                    NavigationService.Navigate(new EditProductPage(tovar));
                }
            }
        }
    }
}
