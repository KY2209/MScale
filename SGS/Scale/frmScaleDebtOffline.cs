using SGS.Models;
using SGS.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS.Scale
{
    public partial class frmScaleDebtOffline : Form
    {
        private SGS.Models.Scale_Offline objScale = new Models.Scale_Offline();
        private SGS.Models.Bill objBill = new Models.Bill();
        private SGS.Models.Customer_Offline objCustomer = new Models.Customer_Offline();
        private int scaleId = 0, currIndex = 0, CustomerId = -1;
        private List<Customer> objListCustomer = new List<Customer>();
        private DataTable objTableCustomer = new DataTable();

        public frmScaleDebtOffline()
        {
            InitializeComponent();
        }

        private void frmScaleDebtOffline_Load(object sender, EventArgs e)
        {
            this.dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            this.dtpTo.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
            this.setDataToCustomerCollection();
            this.getScaleData();
        }

        #region method setDataToCustomerCollection
        private void setDataToCustomerCollection()
        {
            AutoCompleteStringCollection auto1 = new AutoCompleteStringCollection();
            txtKeyword.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtKeyword.AutoCompleteSource = AutoCompleteSource.CustomSource;

            this.objTableCustomer = this.objCustomer.getCustomer();
            for (int i = 0; i < this.objTableCustomer.Rows.Count; i++)
            {
                auto1.Add(this.objTableCustomer.Rows[i]["name"].ToString());
            }

            txtKeyword.AutoCompleteCustomSource = auto1;
        }
        #endregion

        #region method frmScaleDebtOffline_KeyDown
        private void frmScaleDebtOffline_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
            else if (e.KeyCode == Keys.F9)
            {
                this.btnPrintBill.PerformClick();
            }
        }
        #endregion

        #region method getScaleData
        private void getScaleData()
        {
            try
            {
                int StatusScale = -1;
                double totalDebt = 0;

                DataTable objTableScale = this.objScale.getScale(-1, this.txtKeyword.Text, this.dtpFrom.Value, this.dtpTo.Value, -1, "", StatusScale);
                this.dgvScale.AutoGenerateColumns = false;
                this.dgvScale.AllowUserToAddRows = false;
                
                if (objTableScale != null)
                {
                    this.dgvScale.DataSource = objTableScale;
                }

                for (int i = 0; i < this.dgvScale.RowCount; i++)
                {
                    totalDebt += double.Parse(this.dgvScale.Rows[i].Cells["dgvScalemoneyDebt"].Value.ToString());
                }

                this.lblTotalDebt.Text = string.Format("{0:#,##0}", totalDebt);
            }
            catch
            {

            }
        }
        #endregion

        #region method btnSearchPartner_Click
        private void btnSearchPartner_Click(object sender, EventArgs e)
        {
            //frmSelectPartner objfrmSelectPartner = new frmSelectPartner();
            //objfrmSelectPartner.ShowDialog();
            //if (objfrmSelectPartner.objCustomer.id > 0)
            //{
            //    this.txtKeyword.Text = objfrmSelectPartner.objCustomer.name;
            //    this.getScaleData();
            //}
            this.getScaleData();
        }
        #endregion

        #region method dgvScale_CellEnter
        private void dgvScale_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.currIndex = e.RowIndex;
            this.scaleId = int.Parse(this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleId"].Value.ToString());
            if (this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleProductNumber"].Value.ToString() != "0")
            {
                this.btnPrintBill.Enabled = true;
            }
            else
            {
                this.btnPrintBill.Enabled = false;
            }

            if (this.dgvScale.Rows[e.RowIndex].Cells["dgvScalemoneyDebt"].Value.ToString() != "0")
            {
                this.btnPayment.Enabled = true;
            }
            else
            {
                this.btnPayment.Enabled = false;
            }
        }
        #endregion

        #region method btnPrintBill_Click
        private void btnPrintBill_Click(object sender, EventArgs e)
        {
            frmReportsView objfrmReportsView = new frmReportsView();
            objfrmReportsView.ReportName = Common.getScaleBillType(Common.ScaleBillType);// Common.ScaleBillType.ToString().Replace("0", "ScaleBillA5").Replace("1", "ScaleBillA5_P").Replace("2", "ScaleBillA4").Replace("3", "ScaleBillA4NoImg").Replace("3", "ScaleBillA4NoImg").Replace("5", "ScaleBillA5_PService").Replace("4", "ScaleBillA5Service");
            objfrmReportsView.SoPhieu = this.scaleId.ToString();
            objfrmReportsView.ThoiGianCanLan1 = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeIn"].Value.ToString()).ToString("dd/MM/yyyy HH:mm");
            objfrmReportsView.ThoiGianCanLan2 = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeOut"].Value.ToString()).ToString("dd/MM/yyyy HH:mm");
            objfrmReportsView.TenKhachHang = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            objfrmReportsView.DiaChi = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            objfrmReportsView.SoDienThoai = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerPhone"].Value.ToString();
            objfrmReportsView.BienSoXe = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            objfrmReportsView.LaiXe = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleDriverName"].Value.ToString();
            objfrmReportsView.HangHoa = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductName"].Value.ToString();
            objfrmReportsView.DonViTinh = "Kg";
            objfrmReportsView.TrongLuongCanLan1 = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightIn"].Value.ToString();
            objfrmReportsView.TrongLuongCanLan2 = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightOut"].Value.ToString();
            objfrmReportsView.KhoiLuongHang = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value.ToString();
            objfrmReportsView.TapChat = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightImpurity"].Value.ToString()));
            objfrmReportsView.DonGia = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString();
            objfrmReportsView.ThanhTien = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductMoney"].Value.ToString();
            objfrmReportsView.ShowDialog();
        } 
        #endregion

        #region method btnPrintReport_Click
        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            frmReportsView objfrmReportsView = new frmReportsView();
            objfrmReportsView.ReportName = "ReportsScaleDebt";
            objfrmReportsView.objTableReportsGatRepInOut = (DataTable)this.dgvScale.DataSource;
            objfrmReportsView.ThoiGian = "Từ ngày " + this.dtpFrom.Value.ToString("dd/MM/yyyy") + " đến ngày " + this.dtpTo.Value.ToString("dd/MM/yyyy");
            objfrmReportsView.ShowDialog();
        } 
        #endregion

        #region method btnPayment_Click
        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (float.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTotalMoney"].Value.ToString()) == 0)
            {
                return;
            }

            frmScalePaymentOffline objfrmScalePaymentOffline = new frmScalePaymentOffline();
            objfrmScalePaymentOffline.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            objfrmScalePaymentOffline.Text = "Thanh toán";
            objfrmScalePaymentOffline.cbbTypeId.SelectedIndex = 1;
            objfrmScalePaymentOffline.cbbTypeId.Enabled = false;
            objfrmScalePaymentOffline.customerId = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerId"].Value.ToString());
            objfrmScalePaymentOffline.txtCustomerName.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            objfrmScalePaymentOffline.btnSearchPartner.Enabled = false;
            objfrmScalePaymentOffline.txtCustomerAddress.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            objfrmScalePaymentOffline.txtScaleId.Text = this.scaleId.ToString();
            objfrmScalePaymentOffline.txtMoney.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScalemoneyDebt"].Value.ToString()));
            objfrmScalePaymentOffline.txtMoney.ReadOnly = false;
            objfrmScalePaymentOffline.btnAdd.Enabled = false;
            objfrmScalePaymentOffline.scaleId = this.scaleId;
            objfrmScalePaymentOffline.billId = 0;

            objfrmScalePaymentOffline.ShowDialog();
            if (objfrmScalePaymentOffline.statusCode == "OK")
            {
                this.getScaleData();
            }
        } 
        #endregion

        #region method btnPrintBillPayment_Click
        private void btnPrintBillPayment_Click(object sender, EventArgs e)
        {

        } 
        #endregion

        #region method btnAddInOut_Click
        private void btnAddInOut_Click(object sender, EventArgs e)
        {
            frmScalePaymentOffline objfrmScalePaymentOffline = new frmScalePaymentOffline();
            objfrmScalePaymentOffline.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            objfrmScalePaymentOffline.Text = "Thanh toán";
            objfrmScalePaymentOffline.cbbTypeId.SelectedIndex = 1;
            objfrmScalePaymentOffline.cbbTypeId.Enabled = true;
            objfrmScalePaymentOffline.customerId = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerId"].Value.ToString());
            objfrmScalePaymentOffline.txtCustomerName.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            objfrmScalePaymentOffline.btnSearchPartner.Enabled = false;
            objfrmScalePaymentOffline.txtCustomerAddress.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            objfrmScalePaymentOffline.txtScaleId.Text = this.scaleId.ToString();
            objfrmScalePaymentOffline.txtMoney.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScalemoneyDebt"].Value.ToString()));
            objfrmScalePaymentOffline.txtMoney.ReadOnly = false;
            objfrmScalePaymentOffline.btnAdd.Enabled = false;
            objfrmScalePaymentOffline.scaleId = this.scaleId;
            objfrmScalePaymentOffline.billId = 0;

            objfrmScalePaymentOffline.ShowDialog();
            if (objfrmScalePaymentOffline.statusCode == "OK")
            {
                this.getScaleData();
            }
        }
        #endregion

        #region method btnFindPartner_Click
        private void btnFindPartner_Click(object sender, EventArgs e)
        {
            frmSelectPartner objfrmSelectPartner = new frmSelectPartner();
            objfrmSelectPartner.ShowDialog();
            if (objfrmSelectPartner.objCustomerOffline.id > 0)
            {
                this.txtKeyword.Text = objfrmSelectPartner.objCustomerOffline.name;

                try
                {
                    int StatusScale = -1;
                    double totalDebt = 0;

                    DataTable objTableScale = this.objScale.getScale(-1, this.txtKeyword.Text, this.dtpFrom.Value, this.dtpTo.Value, -1, "", StatusScale);
                    this.dgvScale.AutoGenerateColumns = false;
                    this.dgvScale.AllowUserToAddRows = false;

                    if (objTableScale != null)
                    {
                        this.dgvScale.DataSource = objTableScale;
                    }

                    for (int i = 0; i < this.dgvScale.RowCount; i++)
                    {
                        totalDebt += double.Parse(this.dgvScale.Rows[i].Cells["dgvScalemoneyDebt"].Value.ToString());
                    }

                    this.lblTotalDebt.Text = string.Format("{0:#,##0}", totalDebt);
                }
                catch
                {

                }
            }
        }        
        #endregion

        #region method txtKeyword_KeyDown
        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && this.txtKeyword.Text.Trim() != "")
            {
                for (int i = 0; i < this.objListCustomer.Count; i++)
                {
                    if (this.objListCustomer[i].name.Trim().ToUpper() == this.txtKeyword.Text.Trim().ToUpper())
                    {
                        this.CustomerId = this.objListCustomer[i].id;

                        try
                        {
                            int StatusScale = -1;
                            double totalDebt = 0;

                            DataTable objTableScale = this.objScale.getScale(-1, this.txtKeyword.Text, this.dtpFrom.Value, this.dtpTo.Value, -1, "", StatusScale);
                            this.dgvScale.AutoGenerateColumns = false;
                            this.dgvScale.AllowUserToAddRows = false;

                            if (objTableScale != null)
                            {
                                this.dgvScale.DataSource = objTableScale;
                            }

                            for (int j = 0; j < this.dgvScale.RowCount; j++)
                            {
                                totalDebt += double.Parse(this.dgvScale.Rows[j].Cells["dgvScalemoneyDebt"].Value.ToString());
                            }

                            this.lblTotalDebt.Text = string.Format("{0:#,##0}", totalDebt);
                        }
                        catch
                        {

                        }
                    }
                }
            }
            else if (e.KeyCode == Keys.Enter)
            {
                this.getScaleData();
                this.dgvScale.Focus();
            }
        }
        #endregion

        #region method ctmPrintBill_Click
        private void ctmPrintBill_Click(object sender, EventArgs e)
        {
            this.btnPrintBill.PerformClick();
        }
        #endregion

        #region method ctmPayment_Click
        private void ctmPayment_Click(object sender, EventArgs e)
        {
            this.btnPayment.PerformClick();
        }
        #endregion

        #region method ctmAddInOut_Click
        private void ctmAddInOut_Click(object sender, EventArgs e)
        {
            this.btnAddInOut.PerformClick();
        }
        #endregion

        #region method btnScaleDebtInfoOffline_Click
        private void btnScaleDebtInfoOffline_Click(object sender, EventArgs e)
        {
            frmScaleDebtInfoOffline objfrmScaleDebtInfoOffline = new frmScaleDebtInfoOffline();
            objfrmScaleDebtInfoOffline.lblCustomerName.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            objfrmScaleDebtInfoOffline.lblCustomerAddress.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            objfrmScaleDebtInfoOffline.customerId = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerId"].Value.ToString());
            objfrmScaleDebtInfoOffline.ShowDialog();
        }
        #endregion

        #region method ctmGeneralInfo_Click
        private void ctmGeneralInfo_Click(object sender, EventArgs e)
        {
            this.btnScaleDebtInfoOffline.PerformClick();
        }
        #endregion

        #region method ctmScaleDebtInfoOffline_Click
        private void ctmScaleDebtInfoOffline_Click(object sender, EventArgs e)
        {
            this.btnScaleDebtInfoOffline.PerformClick();
        }
        #endregion
    }
}
