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
    public partial class PayedAndChange : Form
    {
        float payed = 0;
        bool formOneCall;
        bool collectAll = false;
        public PayedAndChange(bool formOneCall)
        {
            InitializeComponent();
            this.formOneCall = formOneCall;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                payed = float.Parse(textBox1.Text.ToString());
                Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("برجاء ادخال ارقام فقط");
            }


        }

        private void PayedAndChange_FontChanged(object sender, EventArgs e)
        {
        }

        private void Print()
        {
            Close();
        }

        private void PayedAndChange_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (formOneCall)
            {
                if(payed >= 0)
                {
                    var form1 = (Form1)Tag;
                    form1.Enabled = true;
                    form1.print(payed);

                }
                else
                {
                    var form1 = (Form1)Tag;
                    form1.Enabled = true;
                }

            }
            else
            {
                if (payed > 0)
                {
                    var form = (OrderTracking)Tag;
                    form.Enabled = true;
                    form.InDoorCollect(payed, collectAll);
                }
                else
                {
                    var form = (OrderTracking)Tag;
                    form.Enabled = true;
                }

            }

        }

        private void btnCollectAll_Click(object sender, EventArgs e)
        {

            collectAll = true;
            Close();
        }

        private void PayedAndChange_Load(object sender, EventArgs e)
        {
            if (!formOneCall)
            {
                btnCollectAll.Visible = true;
            }

        }

        private void PayedAndChange_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnOk_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Close();
            }

        }
    }
}
