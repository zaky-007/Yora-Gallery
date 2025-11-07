using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yora_Gallery
{
    public class OrderSelect
    {
        //public int id { get; set; }
        public string productName { get; set; }
        public int quantity { get; set; }
        public float price { get; set; }
        public string total { get { return string.Format("{0} LE", quantity * price); } }
    }
}
