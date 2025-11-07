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
    public partial class LocalPrint : Form
    {
        List<Receipt> list;
        string total, id, date, payed, rest, name, phone;
        bool print = false;

        private void LocalPrint_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!print)
            {
                StoreDataBase dataBase = new StoreDataBase();
                dataBase.ClearOrder(Int32.Parse(id));
            }

            var form1 = (Form1)Tag;
            form1.Enabled = true;

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                print = true;
                var form1 = (Form1)Tag;
                this.reportViewer1.PrintDialog();
                this.Close();
                form1.reuse();
                form1.Enabled = true;

            }
            catch (Exception ex)
            {

            }

        }

        public LocalPrint(List<Receipt> list, string total, string id, string date, string payed, string rest, string name, string phone)
        {
            InitializeComponent();

            this.list = list;
            this.total = total;
            this.id = id;
            this.date = date;
            this.payed = payed;
            this.rest = rest;
            this.name = name;
            this.phone = phone;
            print = false;
            if (String.IsNullOrEmpty(phone))
            {
                this.phone = "لا يوجد";
            }
        }

        private void LocalPrint_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnPrint_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnBack_Click(sender, e);
            }

        }

        private void LocalPrint_Load(object sender, EventArgs e)
        {
            ReportDataSource source = new ReportDataSource("dt", list);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(source);
            Microsoft.Reporting.WinForms.ReportParameter[] para = new Microsoft.Reporting.WinForms.ReportParameter[]
            {
                new Microsoft.Reporting.WinForms.ReportParameter("pDate", date),
                new Microsoft.Reporting.WinForms.ReportParameter("pTotal", total),
                new Microsoft.Reporting.WinForms.ReportParameter("pOrderId", id),
                new Microsoft.Reporting.WinForms.ReportParameter("pPayed", payed),
                new Microsoft.Reporting.WinForms.ReportParameter("pRest", rest),
                new Microsoft.Reporting.WinForms.ReportParameter("pName", name),
                new Microsoft.Reporting.WinForms.ReportParameter("pPhone", phone)
            };
            this.reportViewer1.LocalReport.SetParameters(para);
            var x = new System.Drawing.Printing.PageSettings();
            x.PaperSize = new System.Drawing.Printing.PaperSize("page name", 8 * 38, Height(list.Count));
            x.Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0);
            this.reportViewer1.SetPageSettings(x);
            this.reportViewer1.RefreshReport();
        }

        private int Height(int count)
        {
            if (count > 1)
            {
                return (13 * 38) + Convert.ToInt32(((count - 2) * 0.7) + 1) * 38;
            }

            return 13 * 38;
        }

    }
}
