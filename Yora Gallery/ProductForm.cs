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
    public partial class ProductForm : Form
    {
        private string productName;
        private float productPrice;
        private int productId;
        StoreDataBase database = new StoreDataBase();

        public ProductForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(nameTextBox.Text) && !String.IsNullOrEmpty(priceTextBox.Text))
            {
                productName = nameTextBox.Text.ToString();

                try
                {
                    productPrice = float.Parse(priceTextBox.Text.ToString());
                    if (database.CheckExistsProduct(productName))
                    {
                        database.ProductInsert(productName, productPrice);
                        dataGridView1.DataSource = database.SelectAllProducts();
                        MessageBox.Show("تمت الإضافة");
                        reuse();
                    }
                    else
                    {
                        MessageBox.Show("تم تسجيل هذا المنتج مسبقاً");
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("سعر المنتج غير صحيح, برجاء كتابة ارقام فقط");
                }
            }
            else
            {
                MessageBox.Show("برجاء تسجيل بيانات المنتج اولا");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(nameTextBox.Text) && !String.IsNullOrEmpty(priceTextBox.Text))
            {
                productName = nameTextBox.Text.ToString();

                try
                {
                    productPrice = float.Parse(priceTextBox.Text.ToString());

                    database.ProductUpdate(productId, productName, productPrice);
                    dataGridView1.DataSource = database.SelectAllProducts();
                    MessageBox.Show("تم التعديل");
                    reuse();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("سعر المنتج غير صحيح, برجاء كتابة ارقام فقط");
                }
            }
            else
            {
                MessageBox.Show("برجاء اختيار المنتج اولا");
            }
        }

        private void reuse()
        {
            nameTextBox.Text = "";
            priceTextBox.Text = "";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var form1 = (Form1)Tag;
            form1.Enabled = true;
            Close();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                productId = Int32.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
                nameTextBox.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                priceTextBox.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();

            }
            catch (Exception ex)
            {
            }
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
                    dataGridView1.DataSource = database.SelectAllProducts();
                }
                else
                {
                    dataGridView1.DataSource = database.SearchSelectProducts(txt);
                }
            }
            catch (Exception ex)
            {
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(ex + "", "Error", buttons);
            }
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = database.SelectAllProducts();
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

        private void ProductForm_KeyDown(object sender, KeyEventArgs e)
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
