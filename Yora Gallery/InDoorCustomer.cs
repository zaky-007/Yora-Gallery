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
    public partial class InDoorCustomer : Form
    {
        StoreDataBase database = new StoreDataBase();
        private int customerId;
        private string customerName;
        private string customernName;
        private string customerPhone;
        private string customerpPhone;
        private bool doubleCliked = false;

        public InDoorCustomer()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            customerName = NameTextBox.Text.ToString();
            customerPhone = PhoneTextBox.Text.ToString();


            if (!String.IsNullOrEmpty(NameTextBox.Text) && !String.IsNullOrEmpty(PhoneTextBox.Text))
            {// check phone number validation
                if (PhoneTextBox.Text.Length == 11)
                {
                    //check if customer alredy exists before insert
                    if (database.CheckExistsCustomer(customerPhone))
                    {
                        //insert customer data
                        database.InDoorCustomerInsert(customerName, customerPhone);
                        dataGridView1.DataSource = database.SelectAllCustomers();
                        customerId = database.GetCustomerId();
                        MessageBox.Show("تمت الإضافة");
                        Back();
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
                customerPhone = PhoneTextBox.Text.ToString();

                if (!String.IsNullOrEmpty(customerName) && !String.IsNullOrEmpty(customerPhone))
                {
                    if (PhoneTextBox.Text.Length == 11)
                    {

                        database.CustomerUpdate(customerId, customerName, customerPhone);
                        dataGridView1.DataSource = database.SelectAllCustomers();
                        MessageBox.Show("تم التعديل");
                        Back();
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

        private void btnOk_Click(object sender, EventArgs e)
        {
            customerName = NameTextBox.Text.ToString();
            customerPhone = PhoneTextBox.Text.ToString();

            if (doubleCliked)
            {

                if (!String.IsNullOrEmpty(NameTextBox.Text) && !String.IsNullOrEmpty(PhoneTextBox.Text))
                {
                    if (PhoneTextBox.Text.Length == 11)
                    {

                        database.CustomerUpdate(customerId, customerName, customerPhone);
                        Back();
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
                if (!String.IsNullOrEmpty(NameTextBox.Text) && !String.IsNullOrEmpty(PhoneTextBox.Text))
                {// check phone number validation
                    if (PhoneTextBox.Text.Length == 11)
                    {
                        //check if customer alredy exists before insert
                        if (database.CheckExistsCustomer(customerPhone))
                        {
                            //insert customer data
                            database.InDoorCustomerInsert(customerName, customerPhone);
                            customerId = database.GetCustomerId();
                            Back();
                        }
                        else
                        {
                            MessageBox.Show("تم تسجيل هذا العميل مسبقاً");
                            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                            DialogResult result = MessageBox.Show("هل ترغب في تعديل بيانات هذا العميل؟", "", buttons);
                            if (result == DialogResult.Yes)
                            {
                                database.CustomerUpdate(customerId, customerName, customerPhone);
                                Back();
                            }
                            else
                            {
                                NameTextBox.Text = "";
                                PhoneTextBox.Text = "";
                                dataGridView1.DataSource = database.PhoneSearchSelectCustomer(customerPhone);
                            }

                        }
                    }
                    else
                    {
                        MessageBox.Show("رقم الهاتف غير غير صحيح");
                    }

                }
                else
                {
                    MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                    DialogResult result = MessageBox.Show("لا ترغب في تسجيل بيانات العميل؟", "", buttons);
                    if (result == DialogResult.Yes)
                    {
                        //insert customer data
                        database.InDoorCustomerInsert("عميل داخلي", "");
                        customerId = database.GetCustomerId();
                        Back();
                    }
                }

            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var form1 = (Form1)Tag;
            form1.Enabled = true;
            form1.ShippingOredCancel();
            Close();

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                doubleCliked = true;
                customerId = Int32.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
                NameTextBox.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                PhoneTextBox.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();

                customerName = customernName = NameTextBox.Text.ToString();
                customerPhone = customerpPhone = PhoneTextBox.Text.ToString();
            }
            catch (Exception ex)
            {
            }
        }

        private void searchBox_Enter(object sender, EventArgs e)
        {

        }

        private void Back()
        {
            var form1 = (Form1)Tag;
            form1.Enabled = true;
            form1.InDoorCustomerOrderBack(customerId, customerName, customerPhone);
            this.Close();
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

        private void InDoorCustomer_KeyDown(object sender, KeyEventArgs e)
        {
            customerName = NameTextBox.Text.ToString();
            customerPhone = PhoneTextBox.Text.ToString();

            if (e.KeyCode == Keys.Enter)
            {
                if (doubleCliked)
                {
                    if (!CheckUpdateEqualeValues(customerName, customernName, customerPhone, customerpPhone))
                    {
                        MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                        DialogResult result = MessageBox.Show("هل ترغب في تعديل بيانات العميل", "", buttons);
                        if (result == DialogResult.Yes)
                        {
                            Update();
                        }
                        else
                        {
                            Ok();
                        }

                    }
                    else
                    {
                        Ok();
                    }
                }
                else
                {
                    if(String.IsNullOrEmpty(customerName) && String.IsNullOrEmpty(customerPhone))
                    {
                        MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                        DialogResult result = MessageBox.Show("لا ترغب في تسجيل بيانات العميل؟", "", buttons);
                        if (result == DialogResult.Yes)
                        {
                            //insert customer data
                            database.InDoorCustomerInsert("عميل داخلي", "");
                            customerName = "داخلي";
                            customerId = database.GetCustomerId();
                            Back();
                        }

                    }
                    else
                    {
                        Insert();

                    }

                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnBack_Click(sender, e);
            }

        }

        private void InDoorCustomer_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void InDoorCustomer_Load(object sender, EventArgs e)
        {

        }

        private void searchBox_TextChanged_1(object sender, EventArgs e)
        {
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

        private void searchBox_Enter_1(object sender, EventArgs e)
        {
            if (searchBox.Text.ToString() == "...بحث")
            {
                searchBox.Text = "";
                searchBox.ForeColor = Color.Black;
            }
        }

        private void Ok()
        {
            if (!String.IsNullOrEmpty(customerName) && !String.IsNullOrEmpty(customerPhone))
            {
                if (PhoneTextBox.Text.Length == 11)
                {

                    Back();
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
        private void Insert()
        {
            customerName = NameTextBox.Text.ToString();
            customerPhone = PhoneTextBox.Text.ToString();

            if (!String.IsNullOrEmpty(customerName) && !String.IsNullOrEmpty(customerPhone))
            {// check phone number validation
                if (PhoneTextBox.Text.Length == 11)
                {
                    //check if customer alredy exists before insert
                    if (database.CheckExistsCustomer(customerPhone))
                    {
                        //insert customer data
                        database.InDoorCustomerInsert(customerName, customerPhone);
                        dataGridView1.DataSource = database.SelectAllCustomers();
                        customerId = database.GetCustomerId();
                        MessageBox.Show("تمت الإضافة");
                        Back();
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
        private void Update()
        {
            if (!String.IsNullOrEmpty(customerName) && !String.IsNullOrEmpty(customerPhone))
            {
                if (PhoneTextBox.Text.Length == 11)
                {

                    database.CustomerUpdate(customerId, customerName, customerPhone);
                    dataGridView1.DataSource = database.SelectAllCustomers();
                    MessageBox.Show("تم التعديل");
                    Back();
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
        private bool CheckUpdateEqualeValues(string frist, string second, string third, string fourth)
        {
            if((frist == second) && (third == fourth))
            {
                return true;
            }
            return false;
        }

    }
}
