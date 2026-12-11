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
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public bool isAuth { get; set; } = false;
        public MainWindow()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Нажатие на кнопку, перемещение на странциу авторизации и выход из аккаунта
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            UserInfo.isAuth = false;
            UserInfo.curUser = null;
            MainFrame.NavigationService.Navigate(new AuthPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            Page currentPage = MainFrame.Content as Page;
            OrderBtn.Visibility = Visibility.Collapsed;
            if (currentPage.GetType() != typeof(AuthPage))
            {
                NavPan.Visibility = Visibility.Visible;
            }
            else
            {
                NavPan.Visibility = Visibility.Hidden;
            }
            if (currentPage != null)
            {
                FIO.Text = "";
                if (UserInfo.curUser != null)
                {
                    FIO.Text = UserInfo.curUser.FIO;
                    if (UserInfo.curUser.RoleID == 1 || UserInfo.curUser.RoleID == 2)
                    {
                        OrderBtn.Visibility = Visibility.Visible;
                    }
                }
               
               
                Title = currentPage.Title;
            }

        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.NavigationService.CanGoBack)
            MainFrame.NavigationService.GoBack();
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new OrderPage());
        }
    }
}
