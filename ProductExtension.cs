using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace UP02._01
{
    public partial class Product
    {
        public string ImageConverter => (ImageUrl != null) ? $"{Environment.CurrentDirectory}/images/{this.ImageUrl}" : "images/picture.png";
        public BitmapImage ImageConverterBitmap
        {
            get
            {
                try
                {
                    if (ImageConverter == null)
                    {
                        return null;
                    }
                    BitmapImage bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.UriSource = new Uri(ImageConverter, UriKind.Absolute);
                    bmp.EndInit();
                    return bmp;
                }
                catch
                {
                    
                    BitmapImage bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.UriSource = new Uri($"{Environment.CurrentDirectory}/images/picture.png", UriKind.Absolute);
                    bmp.EndInit();
                    return bmp;
                }
            }
            
        }
        public bool isDiscount => Discount > 0;
        public bool isLargeDiscount => Discount > 17;

        public double newPrice => Price / 100 * (100 - Discount);

        public bool isAvaliable => this.Amount != 0;

        public string info => $"{this.Category.Name} | {this.Name}";
    }
}
