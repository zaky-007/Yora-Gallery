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
    public partial class PrintNavigator : Form
    {
        int orderId = 1;
        float total = 0;
        StoreDataBase database = new StoreDataBase();
        List<Receipt> receipts;
        bool local = true;
        int customerId;
        string customerName;
        float chargeCost;
        string customerNumber;
        string customerAddress;
        float payed;
        float rest;
        string chargeCode;
        string name;
        string phone;

        public PrintNavigator(int orderId, float total, float payed, string chargeCode, float chargeCost, int customerId, string name, string phone)
        {
            InitializeComponent();

            this.orderId = orderId;
            this.total = total;
            this.payed = payed;
            this.chargeCost = chargeCost;
            this.chargeCode = chargeCode;
            this.customerId = customerId;
            this.name = name;
            this.phone = phone;
        }

        private void PrintNavigator_Load(object sender, EventArgs e)
        {
            var form1 = (Form1)Tag;

            receiptBindingSource.DataSource = new List<Receipt>();

            if (total <= payed)
            {
                payed = total;
                rest = 0;
            }
            else
            {
                rest = total - payed;

            }

            receipts = database.GetLocalReceiptData(orderId);

            if (chargeCost > 0)
            {
                string[] array = database.GetCustomerData(customerId);
                local = false;
                customerName = array[0];
                customerAddress = array[1];
                customerNumber = array[2];
            }

            for (int i = 0; i < receipts.Count; i++)
            {
                receiptBindingSource.Add(receipts[i]);
                receiptBindingSource.MoveLast();
            }

            if (local)
            {
                using (LocalPrint print = new LocalPrint(receiptBindingSource.DataSource as List<Receipt>,
                    string.Format("{0} LE", total), orderId + "",
                    DateTime.Now.ToString("dd/MM/yyyy"),
                    string.Format("{0} LE", payed),
                    string.Format("{0} LE", rest), name, phone))
                {
                    print.Tag = form1;
                    print.ShowDialog();
                }
            }
            else
            {
                using (ShippingPrint2 print = new ShippingPrint2(receiptBindingSource.DataSource as List<Receipt>,
                    string.Format("{0} LE", total), orderId + "",
                    DateTime.Now.ToString("dd/MM/yyyy"),
                    customerName, customerAddress, customerNumber,
                    string.Format("{0} LE", chargeCost),
                    string.Format("{0} LE", total + chargeCost), chargeCode))
                {
                    print.Tag = form1;
                    print.ShowDialog();
                }

            }

            this.Close();
        }
    }
}
