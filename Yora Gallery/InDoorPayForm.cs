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
    public partial class InDoorPayForm : Form
    {
        private int id;
        private StoreDataBase database = new StoreDataBase();
        private bool collectAll;
        private float payed;
        public InDoorPayForm(int id)
        {
            InitializeComponent();
            this.id = id;
        }

        private void btnCollect_Click(object sender, EventArgs e)
        {
            try
            {
                payed = float.Parse(textBox1.Text);
            }
            catch(Exception ex)
            {
                MessageBox.Show("برجاء ادخال ارقام فقط");
            }

            Close();
        }

        private void btnCollectAll_Click(object sender, EventArgs e)
        {
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show("تأكيد عملية تحصيل كامل المبلغ", "تحصيل", buttons);
            if (result == DialogResult.Yes)
            {
                collectAll = true;
                Close();

            }

        }

        private void InDoorPayForm_FontChanged(object sender, EventArgs e)
        {
        }

        public void InDoorCollect()
        {
            if (collectAll)
            {
                database.InDoorPayedUpdate(id);
            }
            else
            {
                database.InDoorPayedUpdate(id, payed);
            }
        }

        private void InDoorPayForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            InDoorCollect();
            var form = (OrderTracking)Tag;
            form.Enabled = true;
            form.back();

        }
    }
}
