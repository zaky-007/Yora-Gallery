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
    public partial class OrderTracking : Form
    {
        StoreDataBase database = new StoreDataBase();
        private int orderId;
        private string date;
        bool inDoor = false;
        List<ShippingOrder> orders;
        List<OrderSelect> items;
        OrderDetails OrderDetails;
        CheckBox headerCheckBox = new CheckBox();
        SpecificOrderData SpecificOrderData;
        public OrderTracking()
        {
            InitializeComponent();

        }

        private void btnDeleverd_Click(object sender, EventArgs e)
        {
        }

        private void btnCollect_Click(object sender, EventArgs e)
        {
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
        }

        private void OrderTracking_FormClosed(object sender, FormClosedEventArgs e)
        {
            var form1 = (Form1)Tag;
            form1.Enabled = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Enabled = false;
            panel8.Enabled = false;
            radioAll.Checked = false;

            if (comboBox1.Text.ToString() == "طلبات الشحن")
            {
                //change datagridview data source to shipping order class 
                //dataGridView1.DataSource = orderTrackingSelectionBindingSource1;
                comboBox2.Items.Clear();
                comboBox2.Enabled = true;
                comboBox2.Items.Add("المدفوعة");
                comboBox2.Items.Add("غير المدفوعة");
            }
            else if (comboBox1.Text.ToString() == "طلبات داخلي")
            {
                //change datagridview data source to indooor order class 
                comboBox2.Items.Clear();
                comboBox2.Enabled = true;
                comboBox2.Items.Add("خالص الدفع");
                comboBox2.Items.Add("غير خالص الدفع");
            }
            else if (comboBox1.Text.ToString() == "بحث بالرقم")
            {
                CertinOrderSelect certinOrderSelect = new CertinOrderSelect();
                certinOrderSelect.Tag = this;
                this.Enabled = false;
                certinOrderSelect.Show();
            }
            else if (comboBox1.Text.ToString() == "مبيعات اليوم")
            {
                comboBox2.Items.Clear();
                comboBox2.Enabled = true;
                comboBox2.Items.Add("الكل");
                comboBox2.Items.Add("داخلي");
                comboBox2.Items.Add("شحن");
                orders = database.SelectToDaysOrders();
                dataGridView1.DataSource = orders;
                ToDayOrders toDay = new ToDayOrders(orders);
                toDay.Tag = this;
                toDay.Show();
                headerCheckBox.Enabled = true;
            }

            comboBox2.Text = "";
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            headerCheckBox.Enabled = false;
            panel8.Enabled = false;
            inDoor = false;
            radioAll.Checked = false;

            if (comboBox2.Text.ToString() == "المدفوعة")
            {
                orders = database.SelectPayedShippingOrders();
            }
            else if (comboBox2.Text.ToString() == "غير المدفوعة")
            {
                orders = database.SelectNonPayedShippingOrders();

                panel8.Enabled = true;
                radioAll.Checked = true;
                headerCheckBox.Enabled = true;

            }
            else if (comboBox2.Text.ToString() == "خالص الدفع")
            {
                orders = database.SelectPayedOrders();
            }
            else if (comboBox2.Text.ToString() == "غير خالص الدفع")
            {
                orders = database.SelectNonPayedOrders();
                inDoor = true;
            }
            else if (comboBox2.Text.ToString() == "الكل")
            {
                orders = database.SelectToDaysOrders();

            }
            else if (comboBox2.Text.ToString() == "داخلي")
            {
                orders = database.SelectToDaysInDoorOrders();

            }
            else if (comboBox2.Text.ToString() == "شحن")
            {
                orders = database.SelectToDaysShippingOrders();

            }

            dataGridView1.DataSource = orders;
            dataGridView1.Refresh();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                orderId = Int32.Parse(dataGridView1.SelectedRows[0].Cells[1].Value.ToString());
                items = database.SelectedItems(orderId);
                OrderDetails = new OrderDetails(items, inDoor);
                OrderDetails.Tag = this;
                this.Enabled = false;
                OrderDetails.Show(this);

            }
            catch (Exception ex)
            {
            }
        }

        public void SelectSingleOrder(int orderId)
        {
            SpecificOrderData = database.SelectCertinOrder(orderId);
            if (String.IsNullOrEmpty(SpecificOrderData.chargeCode))
            {
                // this order is out door
                SpecificOrder order = new SpecificOrder(SpecificOrderData);
                order.Tag = this;
                this.Enabled = false;
                order.Show(this);
            }
            else
            {
                // this order is in door
                SpecificOrderShipping order = new SpecificOrderShipping(SpecificOrderData);
                order.Tag = this;
                this.Enabled = false;
                order.Show(this);
            }
        }

        private void radioDelevered_CheckedChanged(object sender, EventArgs e)
        {
            orders = database.SelectDeleveredShippingOrders();
            dataGridView1.DataSource = orders;

        }

        private void radioNotDelevered_CheckedChanged(object sender, EventArgs e)
        {
            orders = database.SelectNotDeleveredShippingOrders();
            dataGridView1.DataSource = orders;
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioAll_CheckedChanged(object sender, EventArgs e)
        {
            orders = database.SelectNonPayedShippingOrders();
            dataGridView1.DataSource = orders;
        }

        private void OrderTracking_Load(object sender, EventArgs e)
        {
            //Add a CheckBox Column to the DataGridView Header Cell.

            //Find the Location of Header Cell.
            Point headerCellLocation = this.dataGridView1.GetCellDisplayRectangle(0, -1, true).Location;

            //Place the Header CheckBox in the Location of the Header Cell.
            headerCheckBox.Location = new Point(headerCellLocation.X + 8, headerCellLocation.Y + 2);
            headerCheckBox.BackColor = Color.White;
            headerCheckBox.Size = new Size(18, 18);

            //Assign Click event to the Header CheckBox.
            headerCheckBox.Click += new EventHandler(HeaderCheckBox_Clicked);
            dataGridView1.Controls.Add(headerCheckBox);
            //disable headercheckbox til user choose non payed shipping orders
            headerCheckBox.Enabled = false;

            orderTrackingSelectionBindingSource1.DataSource = new List<ShippingOrder>();

        }

        private void HeaderCheckBox_Clicked(object sender, EventArgs e)
        {
            //Necessary to end the edit mode of the Cell.
            dataGridView1.EndEdit();

            //Loop and check and uncheck all row CheckBoxes based on Header Cell CheckBox.
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                DataGridViewCheckBoxCell checkBox = (row.Cells["dataGridViewCheckBoxColumn1"] as DataGridViewCheckBoxCell);
                checkBox.Value = headerCheckBox.Checked;
            }
        }

        public void InDoorCollect(float payed, bool collectAll)
        {
            Console.WriteLine("here");
            if (collectAll)
            {
                database.InDoorPayedUpdate(orderId);
            }
            else
            {
                Console.WriteLine("Finaly here");

                database.InDoorPayedUpdate(orderId, payed);
            }

            orders = database.SelectNonPayedOrders();
            dataGridView1.DataSource = orders;
            dataGridView1.Refresh();
        }

        public void CollectBtn()
        {
            PayedAndChange pay = new PayedAndChange(false);
            pay.Tag = this;
            this.Enabled = false;
            pay.Show(this);
        }

        private void OrderTracking_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            {
                btnBack_Click(sender, e);
            }
        }

        private float Total()
        {
            float total = 0;

            for(int i = 0; i < orders.Count; i++)
            {
                total += float.Parse(orders[i].total);
            }

            return total;
        }

        private void rjBtnBack_Click(object sender, EventArgs e)
        {
            var form1 = (Form1)Tag;
            form1.Enabled = true;
            Close();
        }

        private void rjBtnCollect_Click(object sender, EventArgs e)
        {
            bool check = true;
            //get list of checkboxs ids checked
            int id = 0;
            List<int> ids = new List<int>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isSelected = Convert.ToBoolean(row.Cells["dataGridViewCheckBoxColumn1"].Value);
                if (isSelected)
                {
                    id = Int32.Parse(row.Cells["idDataGridViewTextBoxColumn"].Value.ToString());
                    ids.Add(id);
                }
            }
            if(ids.Count == 1)
            {
                for(int i = 0; i < orders.Count; i++)
                {
                    if(orders[i].id == ids[0])
                    {
                        if (String.IsNullOrEmpty(orders[i].chargeCost))
                        {
                            Console.WriteLine(ids[0]);
                            InDoorPayForm inDoorPayForm = new InDoorPayForm(ids[0]);
                            inDoorPayForm.Tag = this;
                            this.Enabled = false;
                            inDoorPayForm.Show();
                            check = false;
                            break;
                        }
                    }
                }
            }

            if (ids.Count > 0 && check)
            {
                if (CollectCheckValidation(ids))
                {
                    MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                    DialogResult result = MessageBox.Show($"تأكيد عملية تحصيل عدد {ids.Count} طلب بمبلغ  {database.Total(ids)} جنيهاً", "", buttons);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            for (int i = 0; i < ids.Count; i++)
                            {
                                database.ShippingPayedUpdate(ids[i]);
                            }
                        }
                        catch (Exception ex)
                        {
                        }

                        orders = database.SelectNonPayedShippingOrders();
                        dataGridView1.DataSource = orders;
                    }

                }
                else
                {
                    MessageBox.Show("تأكد من اختيار طلبات شحن فقط");
                }

            }

            dataGridView1.Refresh();
            comboBox2.Text = "";
            headerCheckBox.Checked = false;
        }

        private void rjBtnCharge_Click(object sender, EventArgs e)
        {
            //get list of checkboxs ids checked
            int id = 0;
            List<int> ids = new List<int>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isSelected = Convert.ToBoolean(row.Cells["dataGridViewCheckBoxColumn1"].Value);
                if (isSelected)
                {
                    id = Int32.Parse(row.Cells["idDataGridViewTextBoxColumn"].Value.ToString());
                    ids.Add(id);
                }
            }

            if (ids.Count > 0)
            {

                if (ChargeCheckValidation(ids))
                {
                    MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                    DialogResult result = MessageBox.Show($"تأكيد شحن عدد {ids.Count} طلب؟", "", buttons);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            for (int i = 0; i < ids.Count; i++)
                            {
                                database.ShippingDeleveredUpdate(ids[i]);
                            }

                        }
                        catch (Exception ex)
                        {
                        }

                        if(comboBox1.Text != "مبيعات اليوم")
                        {
                            dataGridView1.DataSource = database.SelectNotDeleveredShippingOrders();

                        }
                    }

                }
                else
                {
                    MessageBox.Show("تأكد من اختيار طلبات شحن فقط");
                }
            }

            dataGridView1.Refresh();
            headerCheckBox.Checked = false;

        }

        private bool ChargeCheckValidation(List<int> ids)
        {
            for(int i = 0; i < orders.Count; i++)
            {
                for(int j = 0; j < ids.Count; j++)
                {
                    if(orders[i].id == ids[j])
                    {
                        //check if this order is in door
                        if(String.IsNullOrEmpty(orders[i].chargeCost))
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        private bool CollectCheckValidation(List<int> ids)
        {
            if(ids.Count > 1)
            {
                for (int i = 0; i < orders.Count; i++)
                {
                    for (int j = 0; j < ids.Count; j++)
                    {
                        if (orders[i].id == ids[j])
                        {
                            //check if this order is in door
                            if (String.IsNullOrEmpty(orders[i].chargeCost))
                            {
                                return false;
                            }
                        }
                    }
                }
            }
            return true;
        }

        public void back()
        {
            orders = database.SelectToDaysOrders();
            dataGridView1.DataSource = orders;

        }
    }
}
