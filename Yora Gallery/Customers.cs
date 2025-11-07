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
    public partial class Customers : Form
    {
        StoreDataBase database = new StoreDataBase();
        public int customerId;
        public string customerName;
        public string customerAddress;
        public string customerPhone;
        private bool doubleCliked = false;
        public Customers()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            customerName = NameTextBox.Text.ToString();
            customerAddress = AddressTextBox.Text.ToString();
            customerPhone = PhoneTextBox.Text.ToString();


            if (!String.IsNullOrEmpty(NameTextBox.Text) && !String.IsNullOrEmpty(AddressTextBox.Text)
                && !String.IsNullOrEmpty(PhoneTextBox.Text))
            {// check phone number validation
                if (PhoneTextBox.Text.Length == 11)
                {
                    //check if customer alredy exists before insert
                    if (database.CheckExistsCustomer(customerPhone))
                    {
                        //insert customer data
                        database.CustomerInsert(customerName, customerAddress, customerPhone);
                        dataGridView1.DataSource = database.SelectAllCustomers();
                        customerId = database.GetCustomerId();
                        MessageBox.Show("تمت الإضافة");
                        NameTextBox.Text = "";
                        AddressTextBox.Text = "";
                        PhoneTextBox.Text = "";

                    }
                    else
                    {
                        MessageBox.Show("بيانات هذا العميل مسجلة بالفعل");
                    }
                }
                else
                {
                    MessageBox.Show("رقم الهاتف غير غير صحيح");
                }

            }
            else
            {
                MessageBox.Show("برجاء تسجيل بيانات العميل اولا");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (doubleCliked)
            {
                customerName = NameTextBox.Text.ToString();
                customerAddress = AddressTextBox.Text.ToString();
                customerPhone = PhoneTextBox.Text.ToString();

                if (!String.IsNullOrEmpty(NameTextBox.Text) && !String.IsNullOrEmpty(AddressTextBox.Text)
        && !String.IsNullOrEmpty(PhoneTextBox.Text))
                {
                    if (PhoneTextBox.Text.Length == 11)
                    {
                        //update customer data
                        database.CustomerUpdate(customerId, customerName, customerAddress, customerPhone);
                        dataGridView1.DataSource = database.SelectAllCustomers();
                        MessageBox.Show("تم التعديل");
                        NameTextBox.Text = "";
                        AddressTextBox.Text = "";
                        PhoneTextBox.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("رقم الهاتف غير غير صحيح");
                    }

                }
                else
                {
                    MessageBox.Show("برجاء تسجيل بيانات العميل اولا");
                }
            }
            else
            {
                MessageBox.Show("قم باختيار العميل اولا");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var form1 = (Form1)Tag;
            form1.Enabled = true;
            Close();
        }

        private void searchBox_TextChanged(object sender, EventArgs e)
        {
            if (searchBox.Text.ToString() == "...بحث")
            {
                searchBox.Text = "";
                searchBox.ForeColor = Color.Black;
            }
            string txt = searchBox.Text.ToString();

            try
            {
                if (txt == "")
                {
                    dataGridView1.DataSource = database.SelectAllCustomers();
                }
                else
                {
                    dataGridView1.DataSource = database.SearchSelectCustomer(txt);
                }
            }
            catch (Exception ex)
            {
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(ex + "", "Error", buttons);
            }
        }

        private void Customers_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = database.SelectAllCustomers();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                doubleCliked = true;
                customerId = Int32.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
                NameTextBox.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                AddressTextBox.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                PhoneTextBox.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();

                customerName = NameTextBox.Text.ToString();
                customerAddress = AddressTextBox.Text.ToString();
                customerPhone = PhoneTextBox.Text.ToString();

            }
            catch (Exception ex)
            {
            }
        }

        private void searchBox_Enter(object sender, EventArgs e)
        {
            if (searchBox.Text.ToString() == "...بحث")
            {
                searchBox.Text = "";
                searchBox.ForeColor = Color.Black;
            }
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

        private void Customers_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAdd_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnBack_Click(sender, e);
            }
        }

    }
}
