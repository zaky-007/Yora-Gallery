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
    public partial class Customer_Manager : Form
    {
        StoreDataBase database = new StoreDataBase();
        private int customerId;
        private string customerName;
        private string customerAddress;
        private string customerPhone;
        private string customernName;
        private string customeraAddress;
        private string customerpPhone;
        private string shippingCode;
        private float chargeCoast;
        private bool allChecked = false;
        private bool doubleCliked = false;
        public Customer_Manager()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

            {
                var form1 = (Form1)Tag;
                form1.Enabled = true;
                form1.ShippingOredCancel();
                Close();
            }
        }

        private void searchBox_TextChanged(object sender, EventArgs e)
        {
            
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

                customerName = customernName = NameTextBox.Text.ToString();
                customerAddress = customeraAddress = AddressTextBox.Text.ToString();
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
            form1.CustomerOrderBack(customerId, customerName, customerAddress, customerPhone, shippingCode, chargeCoast);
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

        private void searchBox_TextChanged_1(object sender, EventArgs e)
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

        private void searchBox_Enter_1(object sender, EventArgs e)
        {
            if (searchBox.Text.ToString() == "...بحث")
            {
                searchBox.Text = "";
                searchBox.ForeColor = Color.Black;
            }
        }

        private void Customer_Manager_KeyDown(object sender, KeyEventArgs e)
        {
            customerName = NameTextBox.Text.ToString();
            customerAddress = AddressTextBox.Text.ToString();
            customerPhone = PhoneTextBox.Text.ToString();
            shippingCode = txt_shippingCode.Text;

            if (e.KeyCode == Keys.Enter)
            {
                if (doubleCliked)
                {
                    if(!Check(customerName, customernName, customerAddress, customeraAddress, customerPhone, customerpPhone))
                    {
                        MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                        DialogResult result = MessageBox.Show("هل تريد تعديل البيانات", "", buttons);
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
                    Insert();
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnExit_Click(sender, e);
            }
        }

        private void Customer_Manager_Load(object sender, EventArgs e)
        {

        }

        private void Insert()
        {

            if ((!String.IsNullOrEmpty(customerName) && !String.IsNullOrEmpty(customerAddress)
                && !String.IsNullOrEmpty(customerPhone) && !String.IsNullOrEmpty(shippingCode)))
            {
                if (PhoneTextBox.Text.Length == 11)
                {
                    if (database.CheckExistsCustomer(customerPhone))
                    {
                        try
                        {
                            chargeCoast = float.Parse(ChargetextBox.Text.ToString());
                            allChecked = true;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("تكلفة الشحن غير صحيحة! برجاء ادخال ارقام فقط.");
                        }

                        if (allChecked)
                        {
                            //insert customer data
                            database.CustomerInsert(customerName, customerAddress, customerPhone);
                            customerId = database.GetCustomerId();
                            MessageBox.Show("تم التسجيل");
                            Back();
                        }
                    }
                    else
                    {
                        MessageBox.Show("تم تسجيل هذا العميل مسبقاً");

                    }

                }
                else
                {
                    MessageBox.Show(" الهاتف غير صحيح");

                }

            }
            else
            {
                MessageBox.Show("برجاء تسجيل بيانات العميل اولا");
            }

        }

        private void Update()
        {

            if ((!String.IsNullOrEmpty(customerName) && !String.IsNullOrEmpty(customerAddress)
                && !String.IsNullOrEmpty(customerPhone) && !String.IsNullOrEmpty(shippingCode)))
            {
                if (PhoneTextBox.Text.Length == 11)
                {
                    try
                    {
                        chargeCoast = float.Parse(ChargetextBox.Text.ToString());
                        allChecked = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("تكلفة الشحن غير صحيحة! برجاء ادخال ارقام فقط.");
                    }

                    if (allChecked)
                    {
                        //insert customer data
                        database.CustomerUpdate(customerId, customerName, customerAddress, customerPhone);
                        MessageBox.Show("تم التعديل");
                        Back();
                    }

                }
                else
                {
                    MessageBox.Show("الهاتف غير صحيح");

                }

            }
            else
            {
                MessageBox.Show("ادخل بيانات العميل اولا");

            }


        }

        private void Ok()
        {

            if ((!String.IsNullOrEmpty(customerName) && !String.IsNullOrEmpty(customerAddress)
                && !String.IsNullOrEmpty(customerPhone) && !String.IsNullOrEmpty(shippingCode)))
            {
                try
                {
                    chargeCoast = float.Parse(ChargetextBox.Text.ToString());
                    allChecked = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("تكلفة الشحن غير صحيحة! برجاء ادخال ارقام فقط.");
                }

                if (allChecked)
                {
                    Back();
                }
            }
            else
            {
                MessageBox.Show("ادخل بيانات العميل اولا");

            }
        }

        private bool Check(string frist, string second, string third, string forth, string fifth, string sixth)
        {
            if ((frist == second) && (third == forth) && (fifth == sixth)) 
            {
                return true;
            }
            return false;
        }
    }
}
