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
    public partial class SpecificOrderShipping : Form
    {
        SpecificOrderData specific;
        StoreDataBase database = new StoreDataBase();

        public SpecificOrderShipping(SpecificOrderData specific)
        {
            InitializeComponent();
            this.specific = specific;
        }

        private void SpecificOrderShipping_Load(object sender, EventArgs e)
        {
            textBoxCustomerName.Text = specific.customerName;
            textBoxPhoneNumber.Text = specific.customerPhone;
            textBoxDate.Text = specific.orderDate;
            textBoxTotal.Text = specific.total;
            textBoxCustomerAddress.Text = specific.customerAddress;
            textBoxChargeCode.Text = specific.chargeCode;
            textBoxChargeCost.Text = specific.chargeCost;
            textBoxTotalPlsChargeCost.Text = (Int32.Parse(specific.total) + Int32.Parse(specific.chargeCost)) + "";
            dataGridView1.DataSource = database.SelectOrder(specific.id);
        }

        private void SpecificOrderShipping_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}
