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
    public partial class InOrOutDoorMsg : Form
    {
        bool inDoor = true;

        public InOrOutDoorMsg()
        {
            InitializeComponent();
        }

        private void btnInDoor_Click(object sender, EventArgs e)
        {
            Back();
        }

        private void btnOutDoor_Click(object sender, EventArgs e)
        {
            inDoor = false;
            Back();
        }

        private void Back()
        {
            var form = (Form1)Tag;
            form.Enabled = true;
            form.StartOrder(inDoor);
            Close();
        }

        private void InOrOutDoorMsg_FormClosed(object sender, FormClosedEventArgs e)
        {
            var form = (Form1)Tag;
            form.Enabled = true;
        }

        private void InOrOutDoorMsg_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}
