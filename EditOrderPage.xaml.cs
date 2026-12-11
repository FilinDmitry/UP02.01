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
    /// Логика взаимодействия для EditOrderPage.xaml
    /// </summary>
    public partial class EditOrderPage : Page
    {
        Zakaz order = new Zakaz();
        public EditOrderPage(Zakaz zsk)
        {

            

            InitializeComponent();
            if (zsk != null)
            {
                Del.Visibility = Visibility.Visible;
                order = zsk;
            }
            DataContext = order;
            Stat.ItemsSource = Core.context.Status.ToList();
            PVZ.ItemsSource = Core.context.PunktVidachi.ToList();
        }
        /// <summary>
        /// Удаление заказа
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Del_Click(object sender, RoutedEventArgs e)
        {
            if (MBHelper.Ask("Вы уверены что хотите удалить заказ?") == MessageBoxResult.Cancel)
            {
                return;
            }
            List<TovarZakaz> tvz = Core.context.TovarZakaz.Where(i => i.ID_zakaz == order.ID).ToList();
            Core.context.TovarZakaz.RemoveRange(tvz);
            Core.context.Zakaz.Remove(order);
            Core.context.SaveChanges();
            MBHelper.ShowInfo("Успешно удалено");
            NavigationService.Navigate(new OrderPage());
            
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (OrdDate.SelectedDate > DostDate.SelectedDate)
            {
                MBHelper.ShowWarning("Доставка не может быть раньше заказа");
            }
            order.KodForTaking = "";
            order.PunktVidachi = PVZ.SelectedItem as PunktVidachi;
            order.Status = Stat.SelectedItem as Status;
            order.Article = Name.Text;
            order.ZakazDate = OrdDate.SelectedDate;
            order.DeliveryDate = DostDate.SelectedDate;
            try
            {
                if (order.ID == 0)
                {
                    Core.context.Zakaz.Add(order);
                    
                }
                Core.context.SaveChanges();
                    MBHelper.ShowInfo("Сохранено");
                    NavigationService.Navigate(new OrderPage());
            }
            catch
            {
                MBHelper.ShowError("Произошла непредвиденная ошибка");
            }
        }
    }
}
