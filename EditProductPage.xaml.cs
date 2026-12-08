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
using System.IO;
using System.Drawing;

namespace UP02._01
{
    /// <summary>
    /// Логика взаимодействия для EditProductPage.xaml
    /// </summary>
    public partial class EditProductPage : Page
    {
        Product prod = null;
        public EditProductPage(Product prod)
        {

            
            InitializeComponent();
            this.prod = prod;
            if (prod == null)
            {
                this.prod = new Product();
                TBlockID.Visibility = Visibility.Hidden;
                ID.Visibility = Visibility.Hidden;
                Del.Visibility = Visibility.Hidden;
            }
            
            Cat.ItemsSource = Core.context.Category.ToList();
            Man.ItemsSource = Core.context.Manufacturer.ToList();
            Sup.ItemsSource = Core.context.Supplier.ToList();
            DataContext = this.prod;
            
            Price.Text = this.prod.Price.ToString("F2");

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog()
            {
                Multiselect = false,
                Filter = "Файлы изображения|*.png;*.jpg"
            };
            if (dlg.ShowDialog() == true)
            {

                
                if (prod.ImageUrl != null)
                {
                    try
                    {
                        using (var image = new Bitmap(dlg.FileName))
                        {
                            int width = image.Width;
                            int height = image.Height;
                            if (width > 300 && height > 200)
                            {
                                MBHelper.ShowWarning("Изображение имеет слишком большой размер, укажите другое изображение");
                                //return;
                            }
                        }
                        string old = prod.ImageUrl;
                        string name = dlg.FileName;
                        string folder = Path.Combine(Environment.CurrentDirectory + "\\images", Path.GetFileName(name));
                        if (prod != null)
                        {
                            
                            prod.ImageUrl = Path.GetFileName(name);
                            Core.context.SaveChanges();
                            
                        }
                        File.Delete(Path.Combine(Environment.CurrentDirectory + "\\images", old));
                        
                        File.Copy(dlg.FileName, folder, true);
                        NavigationService.Navigate(new EditProductPage(prod));
                    }
                    catch (Exception ex)
                    {
                        MBHelper.ShowError("Что-то пошло не так");
                    }
                }
                    
            }
                
        }
            
        

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            double price; int disc = 0, amount = 0;
            if (!double.TryParse(Price.Text, out price) || !int.TryParse(Disc.Text, out disc) || !int.TryParse(Amount.Text, out amount))
            {
                MBHelper.ShowWarning("Введите корректные числовые данные");
                return;
            }
            if (price <= 0 || disc < 0 || amount < 0)
            {
                MBHelper.ShowWarning("Скидка, цена и количество не могут быть меньше 0");
                return;
            }
            if (disc >= 100)
            {
                MBHelper.ShowWarning("Скидка, не должна быть больше 100");
                return;
            }

            try
            {
                prod.Name = Name.Text;
                prod.CategoryID = ((Category)Cat.SelectedItem).ID;
                prod.ManufacturerID = ((Manufacturer)Man.SelectedItem).ID;
                prod.SupplierID = ((Supplier)Sup.SelectedItem).ID;
                prod.Description = Desc.Text;
                prod.Price = price;
                prod.Amount = amount;
                prod.Discount = disc;
                prod.Units = Unit.Text;
                if (prod.ID == 0)
                {
                    Core.context.Product.Add(prod);
                }
                Core.context.SaveChanges();
                MBHelper.ShowInfo("успешно сохранено");
                NavigationService.Navigate(new ProductPage());
            }
            
            catch (Exception ex)
            {
                MBHelper.ShowError(ex.ToString());
            }
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            if (MBHelper.Ask("Вы уверены что хотите удалить товар?") == MessageBoxResult.Cancel)
            {
                return;
            }
            int ID = prod.ID;
            if (null != Core.context.OrderProduct.FirstOrDefault(i => i.ProductID == ID))
            {
                MBHelper.ShowWarning("Товар присуствует в заказе удалитьб его нельзя");
                return;
            }
            
            Core.context.Product.Remove(prod);
            Core.context.SaveChanges();
            MBHelper.ShowInfo("успешно удалено");
            NavigationService.Navigate(new ProductPage());

        }
    }
}
