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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductPage());
        }
        /// <summary>
        /// Нажатие на кнопку авторизации
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            User u = Core.context.User.FirstOrDefault(us => us.Login == Login.Text && us.Password == Passwrod.Text);
            if (u != null)
            {
                UserInfo.curUser = u;
                UserInfo.isAuth = true;
                NavigationService.Navigate(new ProductPage());
            }
            else
            {
                MBHelper.ShowWarning("Неверный логин или пароль");
            }
        }
    }
}
