using SGS.Models;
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
    public partial class frmScaleDebtInfoOffline : Form
    {
        #region declare objects
        public int customerId = 0;
        private Bill_Offline objBill_Offline = new Bill_Offline();
        #endregion

        #region method frmScaleDebtInfoOffline
        public frmScaleDebtInfoOffline()
        {
            InitializeComponent();
        }
        #endregion

        #region method frmScaleDebtInfoOffline_Load
        private void frmScaleDebtInfoOffline_Load(object sender, EventArgs e)
        {
            this.getBill();
        }
        #endregion

        #region method getBill
        private void getBill()
        {
            try
            {
                DataTable objTablePayment = this.objBill_Offline.getBill(this.customerId);

                this.dgvScaleInOutMoney.AutoGenerateColumns = false;
                this.dgvScaleInOutMoney.DataSource = objTablePayment;

                double debtDirect = 0, totalIn = 0, totalOut = 0, moneyDebt = 0;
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

                //if (totalIn > 0)
                //{
                //    this.lblTotalIn.Text = string.Format("{0:#,##0}", totalIn);
                //}
                //else
                //{
                //    this.lblTotalIn.Text = "0";
                //}

                if (totalIn - totalOut > 0)
                {
                    this.lblTotalInOut.Text = string.Format("{0:#,##0}", totalIn - totalOut);
                }
                else
                {
                    this.lblTotalInOut.Text = "0";
                }

                debtDirect = this.objBill_Offline.getDebtDirect(this.customerId);
                moneyDebt = debtDirect - totalIn + totalOut;
                
                if (debtDirect > 0)
                {
                    this.lblDebtDirect.Text = string.Format("{0:#,##0}", debtDirect);
                }
                else
                {
                    this.lblDebtDirect.Text = "0";
                }

                if (moneyDebt > 0)
                {
                    this.lblMoneyDebt.Text = string.Format("{0:#,##0}", moneyDebt);
                }
                else
                {
                    this.lblMoneyDebt.Text = "0";
                }
            }
            catch
            {

            }
        }
        #endregion

        #region method frmScaleDebtInfoOffline_KeyDown
        private void frmScaleDebtInfoOffline_KeyDown(object sender, KeyEventArgs e)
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

        #region method btnPrintReport_Click
        private void btnPrintReport_Click(object sender, EventArgs e)
        {

        }
        #endregion
    }
}
