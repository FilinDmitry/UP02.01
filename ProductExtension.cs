using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UP02._01
{
    public partial class Tovar
    {
        public string ImageConverter => (Photo != null) ? $"{Environment.CurrentDirectory}/images/{this.Photo}" : "images/picture.png";

        public bool isDiscount => Discount > 0;
        public bool isLargeDiscount => Discount > 15;

        public double newPrice => Price / 100 * (100 - Discount);

        public bool isAvaliable => this.NumsAtSklad != 0;

        public string info => $"{this.TovarCategory.Category} | {this.Name}";
    }
}
