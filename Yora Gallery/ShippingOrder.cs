using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yora_Gallery
{
    public class ShippingOrder:Orders
    {
        public bool isSelected { get; set; }
        public string customerAddress { get; set; }
        public string chargeCost { get; set; }
        public string chargeCode { get; set; }
        public string status { get; set; }
        public string payed { get; set; }
        public string rest { get; set; }

    }
}
