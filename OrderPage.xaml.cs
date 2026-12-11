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
            MainLV.ItemsSource = Core.context.Zakaz.ToList();
        }
        /// <summary>
        /// Нажатие кнопки редактирвоние заказа, открывает новую страницу для редактирования заказа
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_ClickLB(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Zakaz tovar = button.DataContext as Zakaz;
            if (tovar != null)
            {
                NavigationService.Navigate(new EditOrderPage(tovar));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditOrderPage(null));
        }
    }
}
