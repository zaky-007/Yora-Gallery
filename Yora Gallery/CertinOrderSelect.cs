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
    public partial class CertinOrderSelect : Form
    {
        public int orderId = 0;
        StoreDataBase dataBase = new StoreDataBase();

        public CertinOrderSelect()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(textOrderId.Text))
            {
                try
                {
                    orderId = int.Parse(textOrderId.Text.ToString());
                    var form = (OrderTracking)Tag;
                    form.Enabled = true;
                    form.SelectSingleOrder(orderId);
                    //Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("صيغة غير صحيحة, برجاء إدخال ارقام فقط");
                }
            }
            else
            {
                MessageBox.Show("برجاء ادخال رقم الطلب");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var form = (OrderTracking)Tag;
            form.Enabled = true;
            Close();
        }
        private const int CP_NOCLOSE_BUTTON = 0x200;
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams myCp = base.CreateParams;
                myCp.ClassStyle = myCp.ClassStyle | CP_NOCLOSE_BUTTON;
                return myCp;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void CertinOrderSelect_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnExit_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);
            }
        }
    }
}
