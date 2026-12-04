using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UP02._01
{
    public partial class Product
    {
        public string ImageConverter => (ImageUrl != null) ? $"{Environment.CurrentDirectory}/images/{this.ImageUrl}" : "images/picture.png";

        public bool isDiscount => Discount > 0;
        public bool isLargeDiscount => Discount > 17;

        public double newPrice => Price / 100 * (100 - Discount);

        public bool isAvaliable => this.Amount != 0;

        public string info => $"{this.Category.Name} | {this.Name}";
    }
}
