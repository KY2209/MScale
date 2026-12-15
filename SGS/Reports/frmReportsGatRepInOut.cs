using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS.Reports
{
    public partial class frmReportsGatRepInOut : Form
    {
        private SGS.Models.Report objReport = new Models.Report();

        public frmReportsGatRepInOut()
        {
            InitializeComponent();
        }

        private void frmReportsGatRepInOut_Load(object sender, EventArgs e)
        {
            this.dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);
            this.dtpTo.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);

            this.getReportData();
        }

        private void frmReportsGatRepInOut_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
            else if (e.KeyCode == Keys.F9)
            {
                this.btnPrintReport.PerformClick();
            }
        }

        private void btnSearchVehicle_Click(object sender, EventArgs e)
        {

        }

        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.getReportData();
            }           
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            frmReportsView objfrmReportsView = new frmReportsView();
            objfrmReportsView.ReportName = "ReportsGatRepInOut";
            objfrmReportsView.objTableReportsGatRepInOut = (DataTable)this.dgvBill.DataSource;
            objfrmReportsView.ThoiGian = "Từ ngày "+this.dtpFrom.Value.ToString("dd/MM/yyyy")+" đến ngày "+this.dtpTo.Value.ToString("dd/MM/yyyy");
            objfrmReportsView.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region method getReportData
        private void getReportData()
        {
            try
            {
                string tmpTimeFrom = this.dtpFrom.Value.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                string tmpTimeTo = this.dtpTo.Value.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                
                DataTable objTableScale = this.objReport.getall(this.txtKeyword.Text, tmpTimeFrom, tmpTimeTo);

                this.dgvBill.AutoGenerateColumns = false;
                this.dgvBill.AllowUserToAddRows = false;

                if (objTableScale != null)
                {
                    this.dgvBill.DataSource = objTableScale;                  
                }

                if (objTableScale.Rows.Count > 0)
                {
                    this.btnPrintReport.Enabled = true;
                }
                else
                {
                    this.btnPrintReport.Enabled = false;
                }

                this.lblTotalItems.Text = this.dgvBill.RowCount.ToString();
            }
            catch
            {

            }
        }
        #endregion

        private void btnEnter_Click(object sender, EventArgs e)
        {
            this.getReportData();
        }
    }
}
