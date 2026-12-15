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
using System.Xml.Linq;

namespace UP02._01
{
    /// <summary>
    /// Логика взаимодействия для EditOrderPage.xaml
    /// </summary>
    public partial class EditOrderPage : Page
    {
        Order order = new Order();
        bool isNew = false;
        public EditOrderPage(Order zsk)
        {

            

            InitializeComponent();
            if (zsk != null)
            {
                isNew = true;
                Name.IsEnabled = true;
                Del.Visibility = Visibility.Visible;
                order = zsk;
            }
            DataContext = order;
            Stat.ItemsSource = Core.context.Status.ToList();
            PVZ.ItemsSource = Core.context.PickUpPoint.ToList();
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            if (MBHelper.Ask("Вы уверены что хотите удалить заказ?") == MessageBoxResult.Cancel)
            {
                return;
            }
            List<OrderProduct> tvz = Core.context.OrderProduct.Where(i => i.OrderID == order.ID).ToList();
            Core.context.OrderProduct.RemoveRange(tvz);
            Core.context.Order.Remove(order);
            Core.context.SaveChanges();
            MBHelper.ShowInfo("Успешно удалено");
            NavigationService.Navigate(new OrderPage());
            
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (OrdDate == null || DostDate == null)
            {
                MBHelper.ShowWarning("Заполнитеты дату доставки и дату заказа");
                return;
            }
            if (OrdDate.SelectedDate > DostDate.SelectedDate)
            {
                MBHelper.ShowWarning("Доставка не может быть раньше заказа");
                return;
            }
            order.CodeForTaking = "";
            order.PickUpPoint = PVZ.SelectedItem as PickUpPoint;
            order.Status = Stat.SelectedItem as Status;
            order.OrderDate = (DateTime)OrdDate.SelectedDate;
            order.DeliveryDate = (DateTime)DostDate.SelectedDate;
            try
            {
                if (order.ID == 0)
                {
                    try
                    {
                        List<string> articleLst = Name.Text.Replace(" ", string.Empty).Split(' ').ToList();
                        if (articleLst.Count() % 2 == 1)
                        {
                            MessageBox.Show("Введен некоректный артикул заказа");
                        }
                        for (int i = 0; i < articleLst.Count(); i+=2)
                        {
                            string TovarArticle = articleLst[i];
                            int amount = int.Parse(articleLst[i + 1]);
                        }
                    }
                    catch (Exception ex)
                    {
                        //MessageBox.Show("Ошибка добавления артикула");
                    }
                    Core.context.Order.Add(order);
                    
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
