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
    public partial class OrderDetails : Form
    {
        List<OrderSelect> orders;
        bool collect = false;
        bool inDoor;
        public OrderDetails(List<OrderSelect> orders, bool inDoor)
        {
            InitializeComponent();
            this.orders = orders;
            this.inDoor = inDoor;
        }

        private void OrderDetails_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < orders.Count; i++)
            {
                orderSelectBindingSource.Add(orders[i]);
                orderSelectBindingSource.MoveLast();
            }

            if (inDoor)
            {
                btnCollect.Visible = true;
            }

            Resize();

        }

        private void OrderDetails_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (collect)
            {
                var orderTracking = (OrderTracking)Tag;
                orderTracking.Enabled = true;
                orderTracking.CollectBtn();
            }
            else
            {
                var orderTracking = (OrderTracking)Tag;
                orderTracking.Enabled = true;
            }

        }
        private void Resize()
        {
            int y = 50 + ((orders.Count + 2) * 19);
            dataGridView1.Size = new Size(257, y);
            this.Size = new Size(297, 164 + y - 50);
        }

        private void btnCollect_Click(object sender, EventArgs e)
        {
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show("تأكيد عملية التحصيل؟", "", buttons);
            if (result == DialogResult.Yes)
            {
                collect = true;
                Close();
            }

        }

        private void OrderDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnCollect_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}
