using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yora_Gallery
{
    class StoreDataBase
    {
        private MySqlConnection connection;
        private string server;
        private string database;
        private string uid;
        private string password;
        private DataTable dt;

        public StoreDataBase()
        {
            Initialize();
        }
        private void Initialize()
        {
            server = "localhost";
            database = "Store";
            uid = "root";
            password = "password";
            string connectionString;
            connectionString = "SERVER=" + server + ";" + "DATABASE=" +
            database + ";" + "UID=" + uid + ";" + "PASSWORD=" + password + ";";

            connection = new MySqlConnection(connectionString);
        }
        private bool OpenConnection()
        {
            try
            {
                connection.Open();
                return true;
            }
            catch (MySqlException ex)
            {
                switch (ex.Number)
                {
                    case 0:
                        MessageBox.Show("Cannot connect to server.  Contact administrator");
                        break;

                    case 1045:
                        MessageBox.Show("Invalid username/password, please try again");
                        break;
                }
                return false;
            }
        }
        private bool CloseConnection()
        {
            try
            {
                connection.Close();
                return true;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        public List<Products> SelectAllProducts()
        {
            return SelectProducts("select * from product; ");
        }
        public List<Products> SearchSelectProducts(string search)
        {
            string query = $"select * from product where Product_Name like '%{search}%'; ";

            return SelectProducts(query);
        }
        private List<Products> SelectProducts(string query)
        {
            List<Products> products = new List<Products>();
            Products product;
            string[] temp = new string[3];

            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    temp[0] = (dataReader["Product_Id"] + "");
                    temp[1] = (dataReader["Product_Name"] + "");
                    temp[2] = (dataReader["Product_Price"] + "");

                    product = new Products() { id = Int32.Parse(temp[0]), name = temp[1], price = float.Parse(temp[2]) };
                    products.Add(product);
                }

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();
            }

            return products;
        }

        public DataTable SelectOrder(int orderId)
        {
            string query = $"select p.Product_Name, o_p.Quantity, o_p.Price from orderd_products o_p inner join product p on o_p.Product_Id = p.Product_Id where Orders_Id = {orderId};";

            return SelectQueryExcute(query);
        }

        private List<CustomersData> selectCustomer(string query)
        {
            List<CustomersData> customers = new List<CustomersData>();
            CustomersData customer;
            string[] temp = new string[4];

            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    temp[0] = (dataReader["Customer_Id"] + "");
                    temp[1] = (dataReader["Customer_Name"] + "");
                    temp[2] = (dataReader["Customer_Address"] + "");
                    temp[3] = (dataReader["Customer_Phone"] + "");

                    customer = new CustomersData() { id = Int32.Parse(temp[0]), name = temp[1], address = temp[2], phone = temp[3] };

                    customers.Add(customer);

                }

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();
            }

            return customers;

        }
        public List<CustomersData> SelectAllCustomers()
        {
            string query = "select * from customer where Customer_Name <> 'داخلي' and Customer_Name <> 'عميل تاخلي' and Customer_Name <> 'عميل داخلي'; ";

            return selectCustomer(query);
        }
        public List<CustomersData> SearchSelectCustomer(string search)
        {
            string query = $"select * from customer where Customer_Name like '%{search}%'; ";

            return selectCustomer(query);
        }
        public List<CustomersData> PhoneSearchSelectCustomer(string phone)
        {
            string query = $"select * from customer where Customer_Phone = '{phone}'; ";

            return selectCustomer(query);
        }


        public SpecificOrderData SelectCertinOrder(int orderId)
        {
            SpecificOrderData specific = new SpecificOrderData();
            string[] temp = new string[7];

            // check if this order is in or out door
            string checkQuery = $"select Orders_Id from shipping where Orders_Id = {orderId};";
            string s = "";

            if (this.OpenConnection() == true)
            {
                MySqlCommand cmd = new MySqlCommand(checkQuery, connection);

                cmd.ExecuteNonQuery();//

                MySqlDataReader dataReader = cmd.ExecuteReader();

                while (dataReader.Read())
                {
                    s = (dataReader["Orders_Id"] + "");
                }

                dataReader.Close();

                this.CloseConnection();
            }

            Console.WriteLine(s + " s here");

            if (String.IsNullOrEmpty(s))
            {
                // order is in door
                string query = $"select c.Customer_Name, c.Customer_Phone, o.Order_Date, o.Total , o.Payed , o.Rest from orders o inner join customer c on o.Customer_Id = c.Customer_Id where o.Orders_Id = {orderId};";

                if (this.OpenConnection() == true)
                {
                    MySqlCommand cmd = new MySqlCommand(query, connection);

                    cmd.ExecuteNonQuery();//

                    MySqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        temp[0] = (dataReader["Customer_Name"] + "");
                        temp[1] = (dataReader["Customer_Phone"] + "");
                        temp[2] = (dataReader["Order_Date"] + "");
                        temp[3] = (dataReader["Total"] + "");
                        temp[4] = (dataReader["Payed"] + "");
                        temp[5] = (dataReader["Rest"] + "");
                    }

                    specific = new SpecificOrderData()
                    {
                        id = orderId,
                        customerName = temp[0],
                        customerPhone = temp[1],
                        orderDate = temp[2],
                        total = temp[3],
                        payed = temp[4],
                        rest = temp[5]
                    };

                    this.CloseConnection();

                    return specific;
                }

            }
            else
            {
                Console.WriteLine("s is not null");
                // order is out door
                string querys = $"select c.Customer_Name, c.Customer_Address ,  c.Customer_Phone, s.Charge_Code , o.Order_Date, o.Total , s.Charge_Cost from orders o inner join customer c on o.Customer_Id = c.Customer_Id inner join shipping s on o.Orders_Id = s.Orders_Id where o.Orders_Id = {orderId};";

                if (this.OpenConnection() == true)
                {
                    Console.WriteLine("connection open");
                    //Create Command
                    MySqlCommand cmd = new MySqlCommand(querys, connection);
                    //Create a data reader and Execute the command
                    MySqlDataReader dataReader = cmd.ExecuteReader();

                    //Read the data and store them in the list
                    while (dataReader.Read())
                    {
                        Console.WriteLine("now in data reader");

                        temp[0] = (dataReader["Customer_Name"] + "");
                        temp[1] = (dataReader["Customer_Address"] + "");
                        temp[2] = (dataReader["Customer_Phone"] + "");
                        temp[3] = (dataReader["Charge_Code"] + "");
                        temp[4] = (dataReader["Order_Date"] + "");
                        temp[5] = (dataReader["Total"] + "");
                        temp[6] = (dataReader["Charge_Cost"] + "");
                    }


                    specific = new SpecificOrderData()
                    {
                        id = orderId,
                        customerName = temp[0],
                        customerAddress = temp[1],
                        customerPhone = temp[2],
                        chargeCode = temp[3],
                        orderDate = temp[4],
                        total = temp[5],
                        chargeCost = temp[6]

                    };

                    dataReader.Close();

                    this.CloseConnection();

                    return specific;
                }

            }

            return specific;
        }

        private List<ShippingOrder> SelectShippingOrders(string query)
        {
            //Create a list to store the result
            List<ShippingOrder> orders = new List<ShippingOrder>();
            ShippingOrder r;
            string[] temp = new string[9];

            //Open connection
            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    temp[0] = (dataReader["Orders_Id"] + "");
                    temp[1] = (dataReader["Customer_Name"] + "");
                    temp[2] = (dataReader["Customer_Address"] + "");
                    temp[3] = (dataReader["Customer_Phone"] + "");
                    temp[4] = (dataReader["Order_Date"] + "");
                    temp[5] = (dataReader["Total"] + "");
                    temp[6] = (dataReader["Charge_Cost"] + "");
                    temp[7] = (dataReader["Charge_Code"] + "");
                    temp[8] = (dataReader["Charge_Status"] + "");

                    r = new ShippingOrder()
                    {
                        id = Int32.Parse(temp[0]),
                        customerName = temp[1],
                        customerAddress = temp[2],
                        customerPhone = temp[3],
                        orderDate = temp[4],
                        total = temp[5],
                        chargeCost = temp[6],
                        chargeCode = temp[7],
                        status = temp[8]
                    };
                    orders.Add(r);
                }

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();

                //return list to be displayed
                return orders;
            }
            else
            {
                return orders;
            }

        }
        public List<ShippingOrder> SelectAllShippingOrders()
        {
            string query = "select s.Orders_Id, c.Customer_Name, c.Customer_Address, c.Customer_Phone, o.Order_Date, o.Total, s.Charge_Cost ,s.Charge_Code ,s.Charge_Status from shipping s inner join customer c on s.Customer_Id = c.Customer_Id inner join orders o on s.Orders_Id = o.Orders_Id ; ";

            return SelectShippingOrders(query);
        }
        public List<ShippingOrder> SelectNonPayedShippingOrders()
        {
            string query = "select s.Orders_Id, c.Customer_Name, c.Customer_Address, c.Customer_Phone, o.Order_Date, o.Total, s.Charge_Cost ,s.Charge_Code ,s.Charge_Status from shipping s inner join customer c on s.Customer_Id = c.Customer_Id inner join orders o on s.Orders_Id = o.Orders_Id where s.Payed = 0; ";

            return SelectShippingOrders(query);
        }
        public List<ShippingOrder> SelectPayedShippingOrders()
        {
            string query = "select s.Orders_Id, c.Customer_Name, c.Customer_Address, c.Customer_Phone, o.Order_Date, o.Total, s.Charge_Cost ,s.Charge_Code , s.Charge_Status  from shipping s inner join customer c on s.Customer_Id = c.Customer_Id inner join orders o on s.Orders_Id = o.Orders_Id where s.Payed = 1 ; ";

            return SelectShippingOrders(query);
        }
        public List<ShippingOrder> SelectDeleveredShippingOrders()
        {
            string query = "select s.Orders_Id, c.Customer_Name, c.Customer_Address, c.Customer_Phone, o.Order_Date, o.Total, s.Charge_Cost , s.Charge_Code , s.Charge_Status from shipping s inner join customer c on s.Customer_Id = c.Customer_Id inner join orders o on s.Orders_Id = o.Orders_Id where Charge_Status = 'تم الشحن' and s.Payed = 0;";

            return SelectShippingOrders(query);
        }
        public List<ShippingOrder> SelectNotDeleveredShippingOrders()
        {
            string query = "select s.Orders_Id, c.Customer_Name, c.Customer_Address, c.Customer_Phone, o.Order_Date, o.Total, s.Charge_Cost , s.Charge_Code , s.Charge_Status from shipping s inner join customer c on s.Customer_Id = c.Customer_Id inner join orders o on s.Orders_Id = o.Orders_Id where Charge_Status = 'لم يتم الشحن' and s.Payed = 0;";

            return SelectShippingOrders(query);
        }

        private List<ShippingOrder> SelectOrders(string query)
        {
            List<ShippingOrder> orders = new List<ShippingOrder>();
            ShippingOrder r;
            string[] temp = new string[7];

            //Open connection
            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    temp[0] = (dataReader["Orders_Id"] + "");
                    temp[1] = (dataReader["Customer_Name"] + "");
                    temp[2] = (dataReader["Customer_Phone"] + "");
                    temp[3] = (dataReader["Order_Date"] + "");
                    temp[4] = (dataReader["Total"] + "");
                    temp[5] = (dataReader["Payed"] + "");
                    temp[6] = (dataReader["Rest"] + "");

                    r = new ShippingOrder()
                    {
                        id = Int32.Parse(temp[0]),
                        customerName = temp[1],
                        customerPhone = temp[2],
                        orderDate = temp[3],
                        total = temp[4],
                        payed = temp[5],
                        rest = temp[6]
                    };
                    orders.Add(r);
                }

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();

                //return list to be displayed
                return orders;
            }
            else
            {
                return orders;
            }
        }
        public List<ShippingOrder> SelectPayedOrders()
        {
            string query = "select o.Orders_Id, c.Customer_Name, c.Customer_Phone, o.Order_Date, o.Total, o.Payed, o.Rest from orders o inner join customer c on o.Customer_Id = c.Customer_Id where Rest = 0; ";

            return SelectOrders(query);
        }
        public List<ShippingOrder> SelectNonPayedOrders()
        {
            string query = "select o.Orders_Id, c.Customer_Name, c.Customer_Phone, o.Order_Date, o.Total, o.Payed, o.Rest from orders o inner join customer c on o.Customer_Id = c.Customer_Id where Rest > 0; ";

            return SelectOrders(query);
        }

        public List<ShippingOrder> SelectToDaysOrders()
        {
            string query = "select o.Orders_Id, c.Customer_Name, c.Customer_Address, c.Customer_Phone, o.Order_Date, o.Total, s.Charge_Cost, s.Charge_Code, s.Charge_Status from shipping s inner join orders o on s.Orders_Id = o.Orders_Id inner join customer c on s.Customer_Id = c.Customer_Id where o.Order_Date = curdate(); ";
            List <ShippingOrder> orders = new List<ShippingOrder>();
            orders = SelectShippingOrders(query);

            query = "select o.Orders_Id, c.Customer_Name, c.Customer_Phone, o.Order_Date, o.Total, o.Payed, o.Rest from orders o inner join customer c on o.Customer_Id = c.Customer_Id where o.Order_Date = curdate();";
            ShippingOrder r;
            string[] temp = new string[7];

            //Open connection
            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    temp[0] = (dataReader["Orders_Id"] + "");
                    temp[1] = (dataReader["Customer_Name"] + "");
                    temp[2] = (dataReader["Customer_Phone"] + "");
                    temp[3] = (dataReader["Order_Date"] + "");
                    temp[4] = (dataReader["Total"] + "");
                    temp[5] = (dataReader["Payed"] + "");
                    temp[6] = (dataReader["Rest"] + "");

                    r = new ShippingOrder()
                    {
                        id = Int32.Parse(temp[0]),
                        customerName = temp[1],
                        customerPhone = temp[2],
                        orderDate = temp[3],
                        total = temp[4],
                        payed = temp[5],
                        rest = temp[6]
                    };
                    if(CheckId(orders, r.id))
                    {
                        orders.Add(r);
                    }
                }

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();
            }

            return orders;
        }
        public List<ShippingOrder> SelectToDaysShippingOrders()
        {
            string query = "select o.Orders_Id, c.Customer_Name, c.Customer_Address, c.Customer_Phone, o.Order_Date, o.Total, s.Charge_Cost, s.Charge_Code, s.Charge_Status from shipping s inner join orders o on s.Orders_Id = o.Orders_Id inner join customer c on s.Customer_Id = c.Customer_Id where o.Order_Date = curdate(); ";

            return SelectShippingOrders(query);
        }
        public List<ShippingOrder> SelectToDaysInDoorOrders()
        {
            string query = "select o.Orders_Id, c.Customer_Name, c.Customer_Phone, o.Order_Date, o.Total, o.Payed, o.Rest from orders o inner join customer c on o.Customer_Id = c.Customer_Id where o.Order_Date = curdate();";

            return SelectOrders(query);
        }

        public float Total(List<int> ids)
        {
            float total = 0;
            for(int i = 0; i < ids.Count; i++)
            {
                string query = $"select Total from orders where Orders_Id = {ids[i]}";

                total += QueryExcute(query, "Total");
            }

            return total;
        }

        private bool CheckId(List<ShippingOrder> orders, int id)
        {
            for(int i = 0; i < orders.Count; i++)
            {
                if(orders[i].id == id)
                {
                    return false;
                }
            }

            return true;
        }

        private void OrderInsert(int orderId, int customerId, int productId, int quantity, float productPrice)
        {
            string insertQuery = $"insert into orderd_products(Orders_Id, Customer_Id, Product_Id, Quantity , Price) values ({orderId}, {customerId}, {productId}, {quantity}, {productPrice});";

            QueryExcute(insertQuery);
        }

        public void CustomerInsert(string name, string address, string phone)
        {
            string insertQuery = $"insert into customer (Customer_Name, Customer_Address, Customer_Phone) values ('{name}', '{address}', '{phone}');";

            QueryExcute(insertQuery);
        }
        public void InDoorCustomerInsert(string name, string phone)
        {
            string insertQuery = $"insert into customer (Customer_Name, Customer_Phone) values ('{name}', '{phone}');";

            QueryExcute(insertQuery);
        }
        public void CustomerUpdate(int id, string name, string address, string phone)
        {
            string nameQuery = $"update customer set Customer_Name = '{name}' where Customer_Id = {id}; ";
            string addressQuery = $"update customer set Customer_Address = '{address}' where Customer_Id = {id}; ";
            string phoneQuery = $"update customer set Customer_Phone = '{phone}' where Customer_Id = {id}; ";

            QueryExcute(nameQuery);
            QueryExcute(addressQuery);
            QueryExcute(phoneQuery);
        }
        public void CustomerUpdate(int id, string name, string phone)
        {
            string nameQuery = $"update customer set Customer_Name = '{name}' where Customer_Id = {id}; ";
            string phoneQuery = $"update customer set Customer_Phone = '{phone}' where Customer_Id = {id}; ";

            QueryExcute(nameQuery);
            QueryExcute(phoneQuery);
        }
        public void ProductInsert(string productName, float productPrice)
        {
            string insertQuery = $"insert into product (Product_Name, Product_Price) values ('{productName}', {productPrice});";

            QueryExcute(insertQuery);
        }
        public void ProductUpdate(int productId, string productName, float productPrice)
        {
            string nameQuery = $"update product set Product_Name = '{productName}' where Product_Id = {productId}; ";
            string priceQuery = $"update product set Product_Price = '{productPrice}' where Product_Id = {productId}; ";

            QueryExcute(nameQuery);
            QueryExcute(priceQuery);
        }
        public void ShippingPayedUpdate(int orderId)
        {
            string Query = $"update shipping set Payed = 1 where Orders_Id = {orderId}; ";

            QueryExcute(Query);

            Query = $"update shipping set Charge_Status = 'تم الشحن' where Orders_Id = {orderId}; ";

            QueryExcute(Query);
        }
        public void InDoorPayedUpdate(int orderId)
        {
            string Query = $"update orders set Rest = 0 where Orders_Id = {orderId};";

            QueryExcute(Query);

            Query = $"update orders set Payed = Total where Orders_Id = {orderId}; ";

            QueryExcute(Query);
        }
        public void InDoorPayedUpdate(int orderId, float payed)
        {
            string Query = $"update orders set Payed = {payed} + Payed where Orders_Id = {orderId};";

            QueryExcute(Query);

            Query = $"update orders set Rest = Total - Payed where Orders_Id = {orderId}; ";

            QueryExcute(Query);
        }
        public void ShippingDeleveredUpdate(int orderId)
        {
            string Query = $"update shipping set Charge_Status = 'تم الشحن' where Orders_Id = {orderId}; ";

            QueryExcute(Query);
        }
        public int GetProductId(string productName)
        {
            string selectQuery = $"select Product_Id from product where Product_Name = '{productName}'; ";

            return CreateQueryExcute(selectQuery, "Product_Id");
        }
        public int GetCustomerId()
        {
            string query2 = "SELECT Customer_Id FROM customer WHERE Customer_Id = (SELECT MAX(Customer_Id) FROM customer);";

            return CreateQueryExcute(query2, "Customer_Id");
        }
        public float GetProductPrice(int productId)
        {
            string selectQuery = $"select Product_Price from product where Product_Id = {productId}; ";

            return QueryExcute(selectQuery, "Product_Price");
        }
        public float GetOrderPrice(int orderId)
        {
            float totalPrice = 0f;

            string query2 = $"select sum(Price) from orderd_products where Orders_Id = {orderId};";

            totalPrice = QueryExcute(query2, "sum(Price)");

            string query = $"update orders set Total = {totalPrice} where Orders_Id = {orderId}; ";

            QueryExcute(query);

            return totalPrice;
        }
        public float GetTotalNonPayed()
        {
            float totalPrice = 0f;

            string query2 = $"select sum(o.Total) from shipping s inner join orders o on s.Orders_Id = o.Orders_Id where s.Payed = 0; ";

            try
            {
                totalPrice = QueryExcute(query2, "sum(o.Total)");
            }
            catch (Exception ex) { }

            return totalPrice;
        }
        public bool CheckExistsProduct(string productName)
        {
            string product = "";
            string selectQuery = $"select Product_Name from product where Product_Name = '{productName}'; ";

            //open connection
            if (this.OpenConnection() == true)
            {
                //create command and assign the query and connection from the constructor
                MySqlCommand cmd = new MySqlCommand(selectQuery, connection);

                //Execute command
                cmd.ExecuteNonQuery();

                MySqlDataReader dataReader = cmd.ExecuteReader();

                while (dataReader.Read())
                {
                    product = dataReader["Product_Name"] + "";
                }

                this.CloseConnection();
            }

            if (product == "")
            {
                return true;
            }

            return false;
        }
        public bool CheckExistsCustomer(string phone)
        {
            string customerId = "";
            string selectQuery = $"select Customer_Id from customer where Customer_Name = '{phone}'; ";

            //open connection
            if (this.OpenConnection() == true)
            {
                //create command and assign the query and connection from the constructor
                MySqlCommand cmd = new MySqlCommand(selectQuery, connection);

                //Execute command
                cmd.ExecuteNonQuery();

                MySqlDataReader dataReader = cmd.ExecuteReader();

                while (dataReader.Read())
                {
                    customerId = dataReader["Customer_Id"] + "";
                }

                this.CloseConnection();
            }

            if (customerId == "")
            {
                return true;
            }

            return false;
        }
        private void QueryExcute(string query)
        {
            //open connection
            if (this.OpenConnection() == true)
            {
                //create command and assign the query and connection from the constructor
                MySqlCommand cmd = new MySqlCommand(query, connection);

                //Execute command
                cmd.ExecuteNonQuery();

                //close connection
                this.CloseConnection();
            }
        }
        private DataTable SelectQueryExcute(string query)
        {
            dt = new DataTable();

            //Open connection
            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                dt.Load(dataReader);

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();
            }

            return dt;
        }
        private int CreateQueryExcute(string query, string column)
        {
            int orderId = 0;

            if (this.OpenConnection() == true)
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);

                cmd.ExecuteNonQuery();//

                MySqlDataReader dataReader = cmd.ExecuteReader();

                while (dataReader.Read())
                {
                    orderId = Int32.Parse(dataReader[column] + "");
                }

                this.CloseConnection();
            }

            return orderId;
        }
        private float QueryExcute(string query, string column)
        {
            float f = 0;

            try
            {
                if (this.OpenConnection() == true)
                {
                    MySqlCommand cmd = new MySqlCommand(query, connection);

                    cmd.ExecuteNonQuery();

                    MySqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        f = float.Parse(dataReader[column] + "");
                    }

                }
            }
            catch (Exception ex)
            {
            }

            this.CloseConnection();

            return f;
        }
        public List<Receipt> GetLocalReceiptData(int orderId)
        {
            string query = $"select p.Product_Name , p.Product_Price, o_p.Quantity, o_p.Price from orderd_products o_p inner join product p on o_p.Product_Id = p.Product_Id where Orders_Id = {orderId}; ";

            //Create a list to store the result
            List<Receipt> receipts = new List<Receipt>();
            Receipt r;
            string[] temp = new string[4];

            //Open connection
            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    temp[0] = (dataReader["Product_Name"] + "");
                    temp[1] = (dataReader["Product_Price"] + "");
                    temp[2] = (dataReader["Quantity"] + "");
                    temp[3] = (dataReader["Price"] + "");

                    r = new Receipt() { id = 1, السعر = Convert.ToDouble(temp[1]), اسم_المنتج = temp[0], الكمية = Convert.ToInt32(temp[2]) };

                    receipts.Add(r);
                }

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();

                //return list to be displayed
                return receipts;
            }
            else
            {
                return receipts;
            }
        }
        public List<OrderSelect> SelectedItems(int orderId)
        {
            string query = $"select p.Product_Name, o_p.Quantity, o_p.Price from orderd_products o_p inner join product p on o_p.Product_Id = p.Product_Id where Orders_Id = {orderId};";
            List<OrderSelect> items = new List<OrderSelect>();
            OrderSelect order;
            string[] temp = new string[3];

            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    temp[0] = (dataReader["Product_Name"] + "");
                    temp[1] = (dataReader["Quantity"] + "");
                    temp[2] = (dataReader["Price"] + "");


                    order = new OrderSelect()
                    {
                        productName = temp[0],
                        quantity = Int32.Parse( temp[1]),
                        price = float.Parse( temp[2])
                    };
                    items.Add(order);
                }

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();

                //return list to be displayed
                return items;
            }
            else
            {
                return items;
            }
        }
        public string[] GetCustomerData(int customerId)
        {
            string query = $"select customer.Customer_Name, customer.Customer_Address, customer.Customer_Phone from customer where Customer_Id = {customerId}; ";

            //Create a list to store the result
            string[] temp = new string[3];

            //Open connection
            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    temp[0] = (dataReader["Customer_Name"] + "");
                    temp[1] = (dataReader["Customer_Address"] + "");
                    temp[2] = (dataReader["Customer_Phone"] + "");
                }

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();

                //return list to be displayed
                return temp;
            }
            else
            {
                return temp;
            }
        }
        public int CreateNewOrder(int customerId, float chargeCost, string shippingCode)
        {
            int id = 0;
            string query = $"INSERT INTO orders(Order_Date, Customer_Id) VALUES(current_DATE (), {customerId});";
            string query2 = "SELECT Orders_Id FROM orders WHERE Orders_Id = (SELECT MAX(Orders_Id) FROM orders);";

            QueryExcute(query);
            id = CreateQueryExcute(query2, "Orders_Id");

            if (chargeCost > 0)
            {
                //out door order
                string insertQuery = $"insert into Shipping(Customer_Id, Orders_Id, Payed, Charge_Cost , Charge_Code , Charge_Status) values ({customerId}, {id}, 0, {chargeCost}, '{shippingCode}', 'لم يتم الشحن');";

                QueryExcute(insertQuery);

            }

            return id;
        }
        public void CancelOrder(int id, float chargeCost)
        {
            string query;

            query = $"delete from orderd_products where Orders_Id = {id};";
            QueryExcute(query);

            if (chargeCost > 0)
            {
                query = $"delete from shipping where Orders_Id = {id};";
                QueryExcute(query);

                query = $"delete from orders where Orders_Id = {id};";
                QueryExcute(query);

            }
            else
            {
                query = $"delete from orders where Orders_Id = {id};";
                QueryExcute(query);
            }

        }
        public void OrderdProductsConfirm(int id, int customerId, List<OrderdProduct> order)
        {
            for (int i = 0; i < order.Count; i++)
            {
                OrderInsert(id, customerId, order[i].id, order[i].quantity, order[i].price);
            }

        }
        public void OrderConfirm(int id, float total, float payed)
        {
            string query = $"update orders set Total = {total}, Payed = {payed}, Rest = {total - payed}  where Orders_Id = {id};";
            QueryExcute(query);

        }
        public void ClearOrder(int id)
        {
            string query;

            query = $"delete from orderd_products where Orders_Id = {id};";
            QueryExcute(query);

        }
        public void Deleverd()
        {
            string query = "select s.Orders_Id from shipping s where Charge_Status = 'لم يتم التوصيل' and s.Payed = 0;";
            List<int> idList = new List<int>();
            int id = 0;

            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    id = Int32.Parse(dataReader["Orders_Id"] + "");
                    idList.Add(id);
                }

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();

            }

            for(int i = 0; i < idList.Count; i++)
            {
                string update = $"update shipping set Charge_Status = 'لم يتم الشحن' where Orders_Id = {idList[i]}; ";
                QueryExcute(update);

            }

            idList = new List<int>();
            query = "select s.Orders_Id from shipping s where Charge_Status = 'تم التوصيل' and s.Payed = 0;";

            if (this.OpenConnection() == true)
            {
                //Create Command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Create a data reader and Execute the command
                MySqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    id = Int32.Parse(dataReader["Orders_Id"] + "");
                    idList.Add(id);
                }

                //close Data Reader
                dataReader.Close();

                //close Connection
                this.CloseConnection();

            }

            for (int i = 0; i < idList.Count; i++)
            {
                string update = $"update shipping set Charge_Status = 'تم الشحن' where Orders_Id = {idList[i]}; ";
                QueryExcute(update);

            }

        }
    }
}
