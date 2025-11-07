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
    public partial class Form1 : Form
    {
        private int customerId = 1;
        private string customerName;
        private float chargeCost;
        private string shippingCode;
        private int productId;
        private string productName;
        private float productPrice;
        private float totalPrice;
        private int orderId;
        private string chargeCode;
        private bool orderOpen = false; //to hold any process during making an order
        private bool inDoor = false;
        private List<OrderdProduct> order = new List<OrderdProduct>();
        OrderdProduct product;
        private float payedF1;
        StoreDataBase database = new StoreDataBase();
        AddDeleteForm add;
        Customer_Manager c = new Customer_Manager();
        InDoorCustomer inDoorCustomer = new InDoorCustomer();
        string phone;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = database.SelectAllProducts();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            
        }
        private void button2_Click(object sender, EventArgs e)
        {
            
        }
        public void reuse()
        {
            searchBox.ForeColor = Color.LightGray;
            searchBox.Text = "...بحث";
            customerId = 1;
            customerName = String.Empty;
            chargeCost = 0f;
            productId = 0;
            productName = String.Empty;
            productPrice = 0f;
            totalPrice = 0f;
            orderId = 0;
            orderOpen = false;
            c = new Customer_Manager();
            dataGridView2.Refresh();
            customer_name.Visible = false;
            charge_lable.Visible = false;
            charge.Visible = false;
            searchBox.Text = "...بحث";
            searchBox.ForeColor = Color.DarkGray;
            total_cost.Text = "0";
            panel1.Enabled = false;
            orderdProductBindingSource.Clear();
            order.Clear();
            order = new List<OrderdProduct>();
        }
        private void button3_Click(object sender, EventArgs e)
        {

            
        }
        private void button5_Click(object sender, EventArgs e)
        {
            
        }
        public void ShippingOredCancel()
        {
            orderOpen = false;
            panel1.Enabled = false;
            //database.DeleteOrder(orderId);
            reuse();
        }
        public void CountExcution(int units)
        {
            if(units > 0)
            {
                for(int i = 0; i < order.Count; i++)
                {
                    if(order[i].id == productId)
                    {
                        order[i].quantity = units;
                        break;
                    }
                }
            }
            else
            {
                for(int i = 0; i < order.Count; i++)
                {
                    if (order[i].id == productId)
                    {
                        orderdProductBindingSource.RemoveAt(i);
                        order.RemoveAt(i);
                        break;
                    }
                }

            }

            dataGridView2.Refresh();
            totalPrice = Total();
            total_cost.Text = totalPrice + "";

        }
        public void CustomerOrderBack(int id, string name, string address, string phone, string shippingCode, float chargeCost)
        {
            panel1.Enabled = true;

            customer_name.Text = name;

            customer_name.Visible = true;
            charge_lable.Visible = true;
            charge.Visible = true;
            charge.Text = chargeCost + "";
            chargeCode = shippingCode;
            this.shippingCode = shippingCode;
            customerId = id;
            this.chargeCost = chargeCost;
            inDoor = false;
            orderId = database.CreateNewOrder(customerId, chargeCost, shippingCode);

        }
        public void InDoorCustomerOrderBack(int id, string name, string phone)
        {
            panel1.Enabled = true;

            customer_name.Text = customerName = name;

            customer_name.Visible = true;
            customerId = id;
            inDoor = true;
            orderId = database.CreateNewOrder(customerId, chargeCost, shippingCode);
            this.phone = phone;
        }
        private bool DuplicationCheck(int productId)
        {
            for (int i = 0; i < order.Count; i++)
            {
                if (productId == order[i].id)
                {
                    return true;
                }
            }
            return false;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (orderOpen)
                {
                    add = new AddDeleteForm();
                    //get product name from first cell in order table
                    //productName = dataGridView2.SelectedRows[0].Cells[0].Value.ToString();
                    productId = Int32.Parse(dataGridView2.SelectedRows[0].Cells[0].Value.ToString());

                    add.Tag = this;
                    this.Enabled = false;
                    add.Show();
                }
            }
            catch (Exception ex)
            {
            }
        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                productId = Int32.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
                if (!DuplicationCheck(productId))
                {
                    product = new OrderdProduct() 
                    { id = productId, 
                        name = dataGridView1.SelectedRows[0].Cells[1].Value.ToString(), 
                        price = float.Parse(dataGridView1.SelectedRows[0].Cells[2].Value.ToString())
                        , quantity = 1 };

                    order.Add(product);
                    totalPrice += product.price;
                    //database.OrderInsert(orderId, customerId, productId, productPrice);
                    orderdProductBindingSource.Add(product);
                    orderdProductBindingSource.MoveLast();
                    //totalPrice = database.GetOrderPrice(orderId);
                    total_cost.Text = totalPrice + "";
                }

            }
            catch (Exception ex)
            {
            }
        }
        private void searchBox_TextChanged(object sender, EventArgs e)
        {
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
        private void العملاءToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Customers c = new Customers();
            c.Tag = this;
            c.Show(this);
            this.Enabled = false;
        }
        private void متابعةالطلباتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrderTracking ot = new OrderTracking();
            ot.Tag = this;
            ot.Show(this);
            this.Enabled = false;
        }
        private void المنتجاتToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ProductForm pf = new ProductForm();
            pf.Tag = this;
            pf.Show(this);
            this.Enabled = false;
        }
        private void searchBox_Enter(object sender, EventArgs e)
        {
            if (searchBox.Text.ToString() == "...بحث")
            {
                searchBox.Text = "";
                searchBox.ForeColor = Color.Black;
            }
        }
        public void print(float payed)
        {
            payedF1 = payed;

            if (payed < totalPrice)
            {
                //rest
                database.OrderConfirm(orderId, totalPrice, payedF1);
            }
            else
            {
                database.OrderConfirm(orderId, totalPrice, totalPrice);
            }

            this.Enabled = false;
            PrintNavigator printNavigator = new PrintNavigator(orderId, totalPrice, payedF1, chargeCode, chargeCost, customerId, customerName, phone);
            printNavigator.Tag = this;
            printNavigator.Show(this);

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
        public void StartOrder(bool inDoor)
        {
            orderOpen = true;
            inDoorCustomer = new InDoorCustomer();
            c = new Customer_Manager();

            if (inDoor)
            {
                inDoorCustomer.Tag = this;
                inDoorCustomer.Show(this);
                this.Enabled = false;
            }
            else
            {
                c.Tag = this;
                c.Show(this);
                this.Enabled = false;
            }
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.F12)
            {
                MessageBox.Show("Done");
                database.Deleverd();
            }
        }
        private float Total()
        {
            totalPrice = 0;
            for(int i = 0; i < order.Count; i++)
            {
                totalPrice += (order[i].price * order[i].quantity);
            }
            return totalPrice;
        }

        private void roundedButton1_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Clicked");

        }

        private void roundedButton2_Click(object sender, EventArgs e)
        {
            
        }

        private void roundedButton3_Click(object sender, EventArgs e)
        {
           
        }

        private void roundedButton4_Click(object sender, EventArgs e)
        {
            
        }

        private void roundedButton5_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Clicked");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Console.WriteLine("Clicked");

        }

        private void roundedButton5_Click_1(object sender, EventArgs e)
        {
            Console.WriteLine("Clicked");

        }

        private void rjButton1_Click(object sender, EventArgs e)
        {
            c = new Customer_Manager();
            inDoorCustomer = new InDoorCustomer();
            if (!orderOpen)
            {
                InOrOutDoorMsg ino = new InOrOutDoorMsg();
                ino.Tag = this;
                ino.Show();
                this.Enabled = false;
            }
            else
            {
                MessageBox.Show("عفواً. يجب انهاء هذا الطلب اولا");
            }
        }

        private void rjButton2_Click(object sender, EventArgs e)
        {
            if (orderOpen)
            {
                string message = "هل ترغب في الغاء هذا الطلب ؟";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(message, "", buttons);

                if (result == DialogResult.Yes)
                {
                    orderOpen = false;
                    database.CancelOrder(orderId, chargeCost);
                    reuse();
                }
            }
            else
            {
                MessageBox.Show("!لا يوجد طلب");
            }
        }

        private void rjButton3_Click(object sender, EventArgs e)
        {
            database.OrderdProductsConfirm(orderId, customerId, order);

            PrintNavigator printNavigator;
            if (orderOpen)
            {
                if (chargeCost > 0)
                {
                    //out door order
                    this.Enabled = false;
                    database.OrderConfirm(orderId, totalPrice, 0);
                    printNavigator = new PrintNavigator(orderId, totalPrice, payedF1, chargeCode, chargeCost, customerId, customerName, phone);
                    printNavigator.Tag = this;
                    printNavigator.Show(this);

                }
                else
                {
                    // in door order 
                    PayedAndChange payed = new PayedAndChange(true);
                    payed.Tag = this;
                    payed.Show(this);
                }
            }
            else
            {
                MessageBox.Show("! لايوجد طلب");
            }
        }

        private void rjButton4_Click(object sender, EventArgs e)
        {
            string message = "                         هل تريد الخروج من البرنامج ؟";
            string title = "";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (orderOpen)
                {
                    string message2 = "              هل ترغب في الغاء هذا الطلب و الخروج ؟";
                    string title2 = "";
                    MessageBoxButtons buttons2 = MessageBoxButtons.YesNo;
                    DialogResult result2 = MessageBox.Show(message2, title2, buttons2);

                    if (result2 == DialogResult.Yes)
                    {
                        //database.DeleteOrder(orderId);
                        this.Close();
                    }
                }
                else
                {
                    this.Close();
                }
            }
        }
    }
}
