using Microsoft.Reporting.WinForms;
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
    public partial class ShippingPrint2 : Form
    {
        List<Receipt> list;
        string total, id, date, customerName, customerAddress, custoemrNumber, chargeCoast, totalPay, chargeCode;
        bool print = false;
        private void ShippingPrint2_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!print)
            {
                StoreDataBase dataBase = new StoreDataBase();
                dataBase.ClearOrder(Int32.Parse(id));

            }

            var form1 = (Form1)Tag;
            form1.Enabled = true;

        }

        private void ShippingPrint2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        public ShippingPrint2(List<Receipt> list, string total, string id, string date, string customerName, string customerAddress, string custoemrNumber, string chargeCoast, string totalPay, string chargeCode)
        {
            InitializeComponent();

            this.list = list;
            this.total = total;
            this.id = id;
            this.date = date;
            this.customerName = customerName;
            this.customerAddress = customerAddress;
            this.custoemrNumber = custoemrNumber;
            this.chargeCoast = chargeCoast;
            this.totalPay = totalPay;
            this.chargeCode = chargeCode;
            print = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                print = true;
                var form1 = (Form1)Tag;
                this.reportViewer1.PrintDialog();
                form1.reuse();
                form1.Enabled = true;
                this.Close();

            }
            catch (Exception ex) { }

        }

        private void ShippingPrint2_Load(object sender, EventArgs e)
        {

            ReportDataSource source = new ReportDataSource("dt", list);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(source);
            Microsoft.Reporting.WinForms.ReportParameter[] para = new Microsoft.Reporting.WinForms.ReportParameter[]
            {
                new Microsoft.Reporting.WinForms.ReportParameter("pDate", date),
                new Microsoft.Reporting.WinForms.ReportParameter("pTotal", total),
                new Microsoft.Reporting.WinForms.ReportParameter("pOrderId", id),
                new Microsoft.Reporting.WinForms.ReportParameter("pCustomerName", customerName),
                new Microsoft.Reporting.WinForms.ReportParameter("pCustomerNumber", custoemrNumber),
                new Microsoft.Reporting.WinForms.ReportParameter("pCustomerAddress", customerAddress),
                new Microsoft.Reporting.WinForms.ReportParameter("pChargeCost", chargeCoast),
                new Microsoft.Reporting.WinForms.ReportParameter("pTotalPlsCharge", totalPay),
                new Microsoft.Reporting.WinForms.ReportParameter("pChargeCode", chargeCode)

            };
            this.reportViewer1.LocalReport.SetParameters(para);
            var x = new System.Drawing.Printing.PageSettings();
            x.PaperSize = new System.Drawing.Printing.PaperSize("page name", 8 * 38, Height(list.Count));
            x.Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0);
            this.reportViewer1.SetPageSettings(x);
            this.reportViewer1.RefreshReport();

        }

        private void btnBack_Click(object sender, EventArgs e)
        {

        }
        private int Height(int count)
        {
            if (count > 1)
            {
                return (16 * 38) + Convert.ToInt32(((count - 2) * 0.7) + 1) * 38;
            }

            return 16 * 38;
        }

    }
}
