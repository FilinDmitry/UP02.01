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
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        public OrderPage()
        {
            InitializeComponent();
            MainLV.ItemsSource = Core.context.Order.ToList();
        }

        private void Button_ClickLB(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Order tovar = button.DataContext as Order;
            if (tovar != null)
            {
                NavigationService.Navigate(new EditOrderPage(tovar));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditOrderPage(null));
        }

        private void MainLV_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (UserInfo.curUser.RoleID == 1)
            {
                Order tovar = MainLV.SelectedItem as Order;
                if (tovar != null)
                {
                    NavigationService.Navigate(new EditOrderPage(tovar));
                }
            }
        }
    }
}
