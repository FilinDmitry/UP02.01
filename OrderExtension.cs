using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP02._01
{
    public partial class Order
    {
        public string Article
        {
            get
            {
                string s = "";
                foreach (var item in Core.context.OrderProduct.Where(i => i.OrderID == ID).ToList())
                {
                    s += item.Product.Article + ", " + item.Amount.ToString() + ", ";
                }
                if (!string.IsNullOrEmpty(s))
                {
                    s = s.Substring(0, s.Length - 2);
                }
                return s;
            }
            set
            { }
        }
    }
}
