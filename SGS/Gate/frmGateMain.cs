using SGS.Gate;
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
    public partial class frmGateMain : Form
    {
        #region method frmGateMain
        public frmGateMain()
        {
            InitializeComponent();
        }
        #endregion

        #region method frmGateMain_Load
        private void frmGateMain_Load(object sender, EventArgs e)
        {
            this.clearControl(this.splitContainer1, "objF1");
            frmGateHome objF1 = new frmGateHome();
            objF1.Name = "objF1";
            objF1.TopLevel = false;
            objF1.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objF1);
            objF1.Show();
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
            this.btnGateHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnGateHistory.ForeColor = Color.White;
            this.btnGateHistory.Enabled = true;

            this.btnGateRepVehicles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnGateRepVehicles.ForeColor = Color.White;
            this.btnGateRepVehicles.Enabled = true;

            //this.btnScaleRepItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            //this.btnScaleRepItems.ForeColor = Color.White;
            //this.btnScaleRepItems.Enabled = true;

            //this.btnScaleRepRevenueDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            //this.btnScaleRepRevenueDetail.ForeColor = Color.White;
            //this.btnScaleRepRevenueDetail.Enabled = true;

            //this.btnScaleRepRevenueGeneral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            //this.btnScaleRepRevenueGeneral.ForeColor = Color.White;
            //this.btnScaleRepRevenueGeneral.Enabled = true;

            this.btnConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnConfig.ForeColor = Color.White;
            this.btnConfig.Enabled = true;

            this.btnConfigManager.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnConfigManager.ForeColor = Color.White;
            this.btnConfigManager.Enabled = true;

            //this.btnPaymentDebt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            //this.btnPaymentDebt.ForeColor = Color.White;
            //this.btnPaymentDebt.Enabled = true;
        }
        #endregion

        #region method btnGateHistory_Click
        private void btnGateHistory_Click(object sender, EventArgs e)
        {
            try
            {
                this.CloseMenu(1001);
                this.btnGateHistory.BackColor = SystemColors.Control;
                this.btnGateHistory.ForeColor = Color.Black;
                this.btnGateHistory.Enabled = false;
                frmGateHistory objfrmGateHistory = new frmGateHistory();
                objfrmGateHistory.TopLevel = false;
                objfrmGateHistory.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmGateHistory);
                objfrmGateHistory.Show();
            }
            catch(Exception ex)
            {

            }
        }
        #endregion

        #region method btnGateRepVehicles_Click
        private void btnGateRepVehicles_Click(object sender, EventArgs e)
        {
            this.CloseMenu(1001);
            this.btnGateRepVehicles.BackColor = SystemColors.Control;
            this.btnGateRepVehicles.ForeColor = Color.Black;
            this.btnGateRepVehicles.Enabled = false;
            frmGateRepVehicles objfrmGateRepVehicles = new frmGateRepVehicles();
            objfrmGateRepVehicles.TopLevel = false;
            objfrmGateRepVehicles.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmGateRepVehicles);
            objfrmGateRepVehicles.Show();
        }
        #endregion

        #region method btnConfig_Click

        private void btnConfig_Click(object sender, EventArgs e)
        {
            this.CloseMenu(1001);
            this.btnConfig.BackColor = SystemColors.Control;
            this.btnConfig.ForeColor = Color.Black;
            this.btnConfig.Enabled = false;
            frmGateConfig objfrmGateConfig = new frmGateConfig();
            objfrmGateConfig.TopLevel = false;
            objfrmGateConfig.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmGateConfig);
            objfrmGateConfig.Show();
        }
        #endregion

        #region method btnConfigManager_Click
        private void btnConfigManager_Click(object sender, EventArgs e)
        {
            this.CloseMenu(1001);
            this.btnConfigManager.BackColor = SystemColors.Control;
            this.btnConfigManager.ForeColor = Color.Black;
            this.btnConfigManager.Enabled = false;
            frmGateConfigManegement objfrmGateConfigManegement = new frmGateConfigManegement();
            objfrmGateConfigManegement.TopLevel = false;
            objfrmGateConfigManegement.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmGateConfigManegement);
            objfrmGateConfigManegement.Show();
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
    }
}
