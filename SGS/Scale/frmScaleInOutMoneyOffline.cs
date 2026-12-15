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
    public partial class frmScaleInOutMoneyOffline : Form
    {
        #region declare objects
        private Bill_Offline objBill_Offline = new Bill_Offline();
        public CategoryPayment_Offline objCategoryPayment = new CategoryPayment_Offline();
        private List<CategoryPayment> objListCategoryPayment = new List<CategoryPayment>();
        private int currIndex = 0;
        #endregion

        #region method frmScaleInOutMoneyOffline
        public frmScaleInOutMoneyOffline()
        {
            InitializeComponent();
        }
        #endregion

        #region method frmScaleInOutMoneyOffline_Load
        private void frmScaleInOutMoneyOffline_Load(object sender, EventArgs e)
        {          
            this.dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day,0,0,0);
            this.dtpTo.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
            this.cbbTypeIdSearch.SelectedIndex = 0;

            this.getBill();
        }
        #endregion

        #region method getBill
        private void getBill()
        {
            try
            {
                int CateId = -1;

                if (this.cbbTypeCate.SelectedValue != null)
                {
                    if (this.cbbTypeCate.Items.Count > 0)
                    {
                        CateId = int.Parse(this.cbbTypeCate.SelectedValue.ToString());
                    }
                }

                string fromDay = this.dtpFrom.Value.ToString("yyyy-MM-dd") + "T" + this.dtpFrom.Value.ToString("HH:mm:ss");
                string toDay = this.dtpTo.Value.ToString("yyyy-MM-dd") + "T" + this.dtpTo.Value.ToString("HH:mm:ss");

                DataTable objTablePayment = this.objBill_Offline.getBill(0);

                this.dgvScaleInOutMoney.AutoGenerateColumns = false;
                this.dgvScaleInOutMoney.DataSource = objTablePayment;

                double totalIn = 0, totalOut = 0;
                for (int i = 0; i < objTablePayment.Rows.Count; i++)
                {
                    if (objTablePayment.Rows[i]["typeId"].ToString() == "1")
                    {
                        totalIn += double.Parse(objTablePayment.Rows[i]["Money"].ToString());
                    }
                    if (objTablePayment.Rows[i]["typeId"].ToString() == "2")
                    {
                        totalOut += double.Parse(objTablePayment.Rows[i]["Money"].ToString());
                    }
                }

                if (totalIn > 0)
                {
                    this.lblTotalIn.Text = string.Format("{0:#,##0}", totalIn);
                }
                else
                {
                    this.lblTotalIn.Text = "0";
                }

                if (totalOut > 0)
                {
                    this.lblTotalOut.Text = string.Format("{0:#,##0}", totalOut);
                }
                else
                {
                    this.lblTotalOut.Text = "0";
                }
            }
            catch
            {

            }
        }
        #endregion

        #region method frmScaleInOutMoneyOffline_KeyDown
        private void frmScaleInOutMoneyOffline_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        #endregion

        #region method btnClose_Click
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region method btnAdd_Click
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmScalePaymentOffline objfrmScalePaymentOffline = new frmScalePaymentOffline();
            objfrmScalePaymentOffline.cbbTypeId.SelectedIndex = 0;
            objfrmScalePaymentOffline.cbbTypeId.Focus();
            objfrmScalePaymentOffline.txtMoney.ReadOnly = false;
            objfrmScalePaymentOffline.btnAdd.PerformClick();
            objfrmScalePaymentOffline.btnAdd.Enabled = false;
            objfrmScalePaymentOffline.ShowDialog();
            this.getBill();
        }
        #endregion

        #region method btnSearch_Click
        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.getBill();
        }
        #endregion

        #region method btnFindPartner_Click
        private void btnFindPartner_Click(object sender, EventArgs e)
        {
            //frmSelectPartner objfrmSelectPartner = new frmSelectPartner();
            //objfrmSelectPartner.ShowDialog();
            //if (objfrmSelectPartner.objCustomer.id > 0)
            //{
            //    this.txtKeyword.Text = objfrmSelectPartner.objCustomer.name;

            //    int CateId = -1;

            //    if (this.cbbTypeCate.Items.Count > 0)
            //    {
            //        CateId = int.Parse(this.cbbTypeCate.SelectedValue.ToString());
            //    }

            //    string fromDay = this.dtpFrom.Value.ToString("yyyy-MM-dd") + "T" + this.dtpFrom.Value.ToString("HH:mm:ss");
            //    string toDay = this.dtpTo.Value.ToString("yyyy-MM-dd") + "T" + this.dtpTo.Value.ToString("HH:mm:ss");

            //    DataTable objTablePayment = this.objPayment.getPayment("", fromDay, toDay, objfrmSelectPartner.objCustomer.id, CateId);

            //    this.dgvScaleInOutMoney.AutoGenerateColumns = false;
            //    this.dgvScaleInOutMoney.DataSource = objTablePayment;

            //}
        }
        #endregion

        #region method cbbTypeIdSearch_SelectedIndexChanged
        private void cbbTypeIdSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
           // int TypeId = -1;
           // if (this.cbbTypeIdSearch.SelectedIndex != 0)
           // {
           //     TypeId = this.cbbTypeIdSearch.SelectedIndex;
           //     DataTable objTable = this.objCategoryPayment.getCategoryPayment("", TypeId, ref objListCategoryPayment);
           //     this.cbbTypeCate.DataSource = objTable;
           //     this.cbbTypeCate.DisplayMember = "name";
           //     this.cbbTypeCate.ValueMember = "id";
           // }
           //else
           // {
           //     this.cbbTypeCate.DataSource = null;
           // }
        }
        #endregion

        #region method cbbTypeCate_SelectedIndexChanged
        private void cbbTypeCate_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.getBill();
        }
        #endregion

        #region method dgvScaleInOutMoney_CellDoubleClick
        private void dgvScaleInOutMoney_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            frmScalePaymentOffline objfrmScalePaymentOffline = new frmScalePaymentOffline();
            objfrmScalePaymentOffline.id = int.Parse(this.dgvScaleInOutMoney.Rows[e.RowIndex].Cells["dgvScaleInOutMoneyId"].Value.ToString());
            objfrmScalePaymentOffline.billId = objfrmScalePaymentOffline.id;
            objfrmScalePaymentOffline.cbbTypeId.SelectedIndex = int.Parse(this.dgvScaleInOutMoney.Rows[e.RowIndex].Cells["dgvScaleInOutMoneyTypeId"].Value.ToString());
            objfrmScalePaymentOffline.cbbTypeCate.SelectedValue = int.Parse(this.dgvScaleInOutMoney.Rows[e.RowIndex].Cells["dgvScaleInOutMoneyTypeCate"].Value.ToString());
            objfrmScalePaymentOffline.customerId = int.Parse(this.dgvScaleInOutMoney.Rows[e.RowIndex].Cells["dgvScaleInOutMoneyCustomerId"].Value.ToString());
            objfrmScalePaymentOffline.txtCustomerName.Text = this.dgvScaleInOutMoney.Rows[e.RowIndex].Cells["dgvScaleInOutMoneyCustomerName"].Value.ToString();
            objfrmScalePaymentOffline.txtScaleId.Text = this.dgvScaleInOutMoney.Rows[e.RowIndex].Cells["dgvScaleInOutMoneyScaleId"].Value.ToString();
            if (objfrmScalePaymentOffline.txtScaleId.Text != "")
            {
                objfrmScalePaymentOffline.btnSearchPartner.Enabled = false;
                objfrmScalePaymentOffline.scaleId = int.Parse(objfrmScalePaymentOffline.txtScaleId.Text);
            }
            else
            {
                objfrmScalePaymentOffline.scaleId = 0;
            }
            objfrmScalePaymentOffline.txtMoney.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScaleInOutMoney.Rows[e.RowIndex].Cells["dgvScaleInOutMoneyMoney"].Value.ToString())) ;
            objfrmScalePaymentOffline.txtNote.Text = this.dgvScaleInOutMoney.Rows[e.RowIndex].Cells["dgvScaleInOutMoneyNote"].Value.ToString();
            objfrmScalePaymentOffline.txtMoney.ReadOnly = false;

            objfrmScalePaymentOffline.btnAdd.PerformClick();
            objfrmScalePaymentOffline.btnAdd.Enabled = false;
            objfrmScalePaymentOffline.ShowDialog();

            if (objfrmScalePaymentOffline.statusCode == "OK")
            {
                this.getBill();
            }
        }
        #endregion

        #region method btnDel_Click
        private void btnDel_Click(object sender, EventArgs e)
        {
            int scaleId = 0;
            if (this.dgvScaleInOutMoney.Rows[this.currIndex].Cells["dgvScaleInOutMoneyScaleId"].Value.ToString() != "")
            {
                scaleId = int.Parse(this.dgvScaleInOutMoney.Rows[this.currIndex].Cells["dgvScaleInOutMoneyScaleId"].Value.ToString());
            }
            if (MessageBox.Show("Bạn có chắc chắn xóa phiếu này không?","Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string msg = this.objBill_Offline.delBill(int.Parse(this.dgvScaleInOutMoney.Rows[this.currIndex].Cells["dgvScaleInOutMoneyId"].Value.ToString()),scaleId);
                if (msg == "OK")
                {
                    this.getBill();
                }
                else
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        #endregion

        #region method dgvScaleInOutMoney_CellEnter
        private void dgvScaleInOutMoney_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.currIndex = e.RowIndex;
        }
        #endregion

        #region method btnPrintBill_Click
        private void btnPrintBill_Click(object sender, EventArgs e)
        {
            frmReportsView objfrmReportsView = new frmReportsView();
            objfrmReportsView.FullName = this.dgvScaleInOutMoney.Rows[this.currIndex].Cells["dgvScaleInOutMoneyCustomerName"].Value.ToString();
            objfrmReportsView.Address = this.dgvScaleInOutMoney.Rows[this.currIndex].Cells["dgvScaleInOutMoneyCustomerAddress"].Value.ToString();
            objfrmReportsView.Note = this.dgvScaleInOutMoney.Rows[this.currIndex].Cells["dgvScaleInOutMoneyNote"].Value.ToString();
            objfrmReportsView.Money = this.dgvScaleInOutMoney.Rows[this.currIndex].Cells["dgvScaleInOutMoneyMoney"].Value.ToString();
            objfrmReportsView.DayCreate = this.dgvScaleInOutMoney.Rows[this.currIndex].Cells["dgvScaleInOutMoneyCreateDay"].Value.ToString();
            objfrmReportsView.ReportName = "ScaleBillMoney";
            objfrmReportsView.ShowDialog();
        }
        #endregion
    }
}
