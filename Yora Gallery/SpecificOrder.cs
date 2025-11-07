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
    public partial class SpecificOrder : Form
    {
        SpecificOrderData specific;
        StoreDataBase database = new StoreDataBase();
        public SpecificOrder(SpecificOrderData specific)
        {
            InitializeComponent();
            this.specific = specific;
        }

        private void SpecificOrder_Load(object sender, EventArgs e)
        {
            textBoxCustomerName.Text = specific.customerName;
            textBoxPhoneNumber.Text = specific.customerPhone;
            textBoxDate.Text = specific.orderDate;
            textBoxTotal.Text = specific.total;
            textBoxPayed.Text = specific.payed;
            textBoxRest.Text = specific.rest;
            dataGridView1.DataSource = database.SelectOrder(specific.id);
        }

        private void SpecificOrder_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}
