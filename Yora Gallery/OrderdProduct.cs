using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yora_Gallery
{
    public class OrderdProduct : Products
    {
        public int quantity { get; set; }

        public string total { get { return string.Format("{0} LE", quantity * price); } }
    }
}
