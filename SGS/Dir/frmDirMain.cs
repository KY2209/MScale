using SGS.Dir;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS
{
    public partial class frmDirMain : Form
    {
        #region method frmDirMain
        public frmDirMain()
        {
            InitializeComponent();
        }
        #endregion

        #region method btnDirCustomer_Click
        private void btnDirCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                this.CloseMenu(1001);
                this.btnDirCustomer.BackColor = SystemColors.Control;
                this.btnDirCustomer.ForeColor = Color.Black;
                this.btnDirCustomer.Enabled = false;
                frmDirCustomer objfrmDirCustomer = new frmDirCustomer();
                objfrmDirCustomer.TopLevel = false;
                objfrmDirCustomer.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmDirCustomer);
                objfrmDirCustomer.Show();
            }
            catch
            {

            }
        }
        #endregion

        #region method btnDirProduct_Click
        private void btnDirProduct_Click(object sender, EventArgs e)
        {
            try
            {
                this.CloseMenu(1001);
                this.btnDirProduct.BackColor = SystemColors.Control;
                this.btnDirProduct.ForeColor = Color.Black;
                this.btnDirProduct.Enabled = false;
                frmDirProduct objfrmDirProduct = new frmDirProduct();
                objfrmDirProduct.TopLevel = false;
                objfrmDirProduct.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmDirProduct);
                objfrmDirProduct.Show();
            }
            catch
            {

            }
        }
        #endregion

        #region method CloseMenu
        private void CloseMenu(int tmpIndex)
        {
            try
            {
                frmMain.currForm = tmpIndex;
                frmMain objMain = (frmMain)this.splitContainer1.Panel2.Controls[0];
                objMain.Close();
            }
            catch
            {
                this.clearControl(this.splitContainer1, "objF1");
            }
        }
        #endregion

        #region method clearControl
        private void clearControl(System.Windows.Forms.SplitContainer ctl, string objName)
        {
            for (int i = 0; i < ctl.Panel2.Controls.Count; i++)
            {
                if (ctl.Panel2.Controls[i].Name.ToString().ToUpper() != objName.ToUpper())
                {
                    ctl.Panel2.Controls.RemoveAt(i);
                    return;
                }
            }
            frmMain.currForm = 1000;
        }
        #endregion

        #region method splitContainer1_Panel2_ControlRemoved
        private void splitContainer1_Panel2_ControlRemoved(object sender, ControlEventArgs e)
        {
            this.btnDirCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnDirCustomer.ForeColor = Color.White;
            this.btnDirCustomer.Enabled = true;

            this.btnDirProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnDirProduct.ForeColor = Color.White;
            this.btnDirProduct.Enabled = true;

            this.btnDirVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnDirVehicle.ForeColor = Color.White;
            this.btnDirVehicle.Enabled = true;

            this.btnDirInOutItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnDirInOutItem.ForeColor = Color.White;
            this.btnDirInOutItem.Enabled = true;

            this.btnDirTools.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnDirTools.ForeColor = Color.White;
            this.btnDirTools.Enabled = true;
        }
        #endregion

        #region method btnDirVehicle_Click
        private void btnDirVehicle_Click(object sender, EventArgs e)
        {
            try
            {
                this.CloseMenu(1001);
                this.btnDirVehicle.BackColor = SystemColors.Control;
                this.btnDirVehicle.ForeColor = Color.Black;
                this.btnDirVehicle.Enabled = false;
                frmDirVehicle objfrmDirVehicle = new frmDirVehicle();
                objfrmDirVehicle.TopLevel = false;
                objfrmDirVehicle.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmDirVehicle);
                objfrmDirVehicle.Show();
            }
            catch
            {

            }
        }
        #endregion

        #region method btnExit_Click
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region method btnDirInOutItem_Click
        private void btnDirInOutItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.CloseMenu(1001);
                this.btnDirInOutItem.BackColor = SystemColors.Control;
                this.btnDirInOutItem.ForeColor = Color.Black;
                this.btnDirInOutItem.Enabled = false;
                frmDirInOutItem objfrmDirInOutItem = new frmDirInOutItem();
                objfrmDirInOutItem.TopLevel = false;
                objfrmDirInOutItem.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmDirInOutItem);
                objfrmDirInOutItem.Show();
            }
            catch
            {

            }
        }
        #endregion

        #region method btnDirTools_Click
        private void btnDirTools_Click(object sender, EventArgs e)
        {
            try
            {
                this.CloseMenu(1001);
                this.btnDirTools.BackColor = SystemColors.Control;
                this.btnDirTools.ForeColor = Color.Black;
                this.btnDirTools.Enabled = false;
                frmDirTools objfrmDirTools = new frmDirTools();
                objfrmDirTools.TopLevel = false;
                objfrmDirTools.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmDirTools);
                objfrmDirTools.Show();
            }
            catch
            {

            }
        }
        #endregion
    }
}
