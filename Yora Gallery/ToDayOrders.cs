using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yora_Gallery
{
    public partial class ToDayOrders : Form
    {
        private List<ShippingOrder> list;
        public ToDayOrders(List<ShippingOrder> list)
        {
            InitializeComponent();
            this.list = list;
        }

        private void ToDayOrders_Load(object sender, EventArgs e)
        {

            LChargeNum.Text = ShippingOrder() + "";
            LChargePay.Text = "0";
            LChargeRest.Text = TotalShipping() + "";
            LChargeTotal.Text = TotalShipping() + "";

            LInDoorNum.Text = InDoorOrder() + "";
            LInDoorPay.Text = PayedOrder() + "";
            LInDoorRest.Text = RestOrder() + "";
            LInDoorTotal.Text = TotalInDoor() + "";

            LTotalNum.Text = TotalNum() + "";
            LTotalPay.Text = PayedOrder() + "";
            LTotalRest.Text = RestOrder() + TotalShipping() + "";
            LTotalTotal.Text = TotalInDoor() + TotalShipping() + "";

        }

        private int InDoorOrder()
        {
            int num = 0;
            for(int i = 0; i < list.Count; i++)
            {
                if (String.IsNullOrEmpty(list[i].chargeCost))
                {
                    num++;
                }
            }
            return num;
        }
        private int ShippingOrder()
        {
            int num = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (!String.IsNullOrEmpty(list[i].chargeCost))
                {
                    num++;
                }
            }
            return num;
        }
        private int TotalNum()
        {
            return list.Count;
        }
        private float PayedOrder()
        {
            float payed = 0;
            for(int i = 0; i < list.Count; i++)
            {
                if (String.IsNullOrEmpty(list[i].chargeCode))
                {
                    payed += float.Parse(list[i].payed);
                }
            }
            return payed;
        }
        private float RestOrder()
        {
            float rest = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (String.IsNullOrEmpty(list[i].chargeCode))
                {
                    rest += float.Parse(list[i].rest);
                }
            }
            return rest;
        }
        private float TotalShipping()
        {
            float Total = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (!String.IsNullOrEmpty(list[i].chargeCode))
                {
                    Total += float.Parse(list[i].total);
                }
            }
            return Total;
        }
        private float TotalInDoor()
        {
            float Total = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (String.IsNullOrEmpty(list[i].chargeCode))
                {
                    Total += float.Parse(list[i].total);
                }
            }
            return Total;
        }

        private void ToDayOrders_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}
