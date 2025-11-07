using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yora_Gallery
{
    public class Receipt
    {
        public int id { get; set; }
        public string اسم_المنتج { get; set; }
        public double السعر { get; set; }
        public int الكمية { get; set; }
        public string الإجمالي { get { return string.Format("{0} LE", السعر * الكمية); } }
    }
}
