using SGS.Models;
using SGS.Scale;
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
    public partial class frmScaleMain : Form, ICameraCleanup
    {
        #region declare objects
        private ConfigXML objConfigXML = new ConfigXML();
        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();
        private SGS.Models.Scale_Offline objScale = new Models.Scale_Offline();
        #endregion

        #region method frmScaleMain
        public frmScaleMain()
        {
            InitializeComponent();
        }
        #endregion
        public Control PanelCameraContainer
        {
            get { return splitContainer1.Panel2; }
        }
        public void StopLive()
        {
            foreach (Control ctrl in splitContainer1.Panel2.Controls)
            {
                if (ctrl is ICameraCleanup cam)
                {
                    cam.StopLive();
                }
            }
        }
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

        #region method btnScaleAndHistory_Click
        private void btnScaleAndHistory_Click(object sender, EventArgs e)
        {
            var tb = this.objScale.checkMineralCode();

            if(tb.Rows.Count > 0)
            {
                                MessageBox.Show(
                    "Một số hàng hóa chưa được gán loại khoáng sản. Vui lòng vào Danh mục hàng hóa để cập nhật trước khi tiếp tục.",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                this.closeSerialPort();

                this.CloseMenu(1001);
                this.btnScaleAndHistory.BackColor = SystemColors.Control;
                this.btnScaleAndHistory.ForeColor = Color.Black;
                this.btnScaleAndHistory.Enabled = false;
               
               
                {
                    frmScaleOffline objfrmScaleOffline = new frmScaleOffline();
                    objfrmScaleOffline.TopLevel = false;
                    objfrmScaleOffline.Dock = DockStyle.Fill;
                    this.splitContainer1.Panel2.Controls.Add(objfrmScaleOffline);
                    objfrmScaleOffline.Show();
                }
            }
            catch (Exception Ex)
            {
                //
            }
        }
        #endregion

        #region method splitContainer1_Panel2_ControlRemoved
        private void splitContainer1_Panel2_ControlRemoved(object sender, ControlEventArgs e)
        {
            this.btnScaleAndHistory.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScaleAndHistory.ForeColor = Color.White;
            this.btnScaleAndHistory.Enabled = true;

            try
            {
                if (frmScaleOffline.objSerialPort != null)
                {
                    if (frmScaleOffline.objSerialPort.IsOpen)
                    {
                        frmScaleOffline.objSerialPort.Close();
                    }
                }
            }
            catch
            {

            }

            this.btnScaleRepVehicles.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScaleRepVehicles.ForeColor = Color.White;
            this.btnScaleRepVehicles.Enabled = true;

            this.btnScaleRepItems.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScaleRepItems.ForeColor = Color.White;
            this.btnScaleRepItems.Enabled = true;

            this.btnScaleRepRevenueDetail.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScaleRepRevenueDetail.ForeColor = Color.White;
            this.btnScaleRepRevenueDetail.Enabled = true;

            this.btnScaleRepRevenueGeneral.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScaleRepRevenueGeneral.ForeColor = Color.White;
            this.btnScaleRepRevenueGeneral.Enabled = true;

            this.btnConfig.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnConfig.ForeColor = Color.White;
            this.btnConfig.Enabled = true;

            this.btnConfigManager.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnConfigManager.ForeColor = Color.White;
            this.btnConfigManager.Enabled = true;

            this.btnPaymentDebt.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnPaymentDebt.ForeColor = Color.White;
            this.btnPaymentDebt.Enabled = true;

            this.btnScaleRepHistory.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScaleRepHistory.ForeColor = Color.White;
            this.btnScaleRepHistory.Enabled = true;

            this.btnInOutMoney.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnInOutMoney.ForeColor = Color.White;
            this.btnInOutMoney.Enabled = true;

        }
        #endregion

        #region method btnConfig_Click
        private void btnConfig_Click(object sender, EventArgs e)
        {
            this.closeSerialPort();

            this.CloseMenu(1001);
            this.btnConfig.BackColor = SystemColors.Control;
            this.btnConfig.ForeColor = Color.Black;
            this.btnConfig.Enabled = false;
            frmScaleConfig objfrmScaleConfig = new frmScaleConfig();
            objfrmScaleConfig.TopLevel = false;
            objfrmScaleConfig.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmScaleConfig);
            objfrmScaleConfig.Show();
        }
        #endregion

        #region method frmScaleMain_Load
        private void frmScaleMain_Load(object sender, EventArgs e)
        {
            this.clearControl(this.splitContainer1, "objF1");
            frmScaleHome objF1 = new frmScaleHome();
            objF1.Name = "objF1";
            objF1.TopLevel = false;
            objF1.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objF1);
            objF1.Show();

            try
            {
                Common.ScaleBillType = short.Parse(this.objConfigXML.GetKey("ScaleBillType"));
            }
            catch
            {

            }
            try
            {
                Common.PrintNotView = bool.Parse(this.objConfigXML.GetKey("PrintNotView"));
            }
            catch
            {

            }
            try
            {
                Common.NumCopies = short.Parse(this.objConfigXML.GetKey("NumCopies"));
            }
            catch
            {

            }
            try
            {
                Common.PrintNoControl = bool.Parse(this.objConfigXML.GetKey("PrintNoControl"));
            }
            catch
            {

            }

            try
            {
                Common.ScaleOneTimes = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleOneTimes"));
            }
            catch
            {

            }

            try
            {
                if(!string.IsNullOrEmpty(this.objConfigXMLSystem.GetKey("UseImpurity")))
                    Common.UseImpurity = bool.Parse(this.objConfigXMLSystem.GetKey("UseImpurity"));
            }
            catch
            {

            }

            try
            {
                Common.RecommendAuto = bool.Parse(this.objConfigXMLSystem.GetKey("RecommendAuto"));
            }
            catch
            {

            }

            

            if (Common.userName.Contains("_can"))
            {
                //this.btnScaleRepHistory.Visible = false;
                this.btnScaleRepSync.Visible = false;
                this.btnConfig.Visible = false;
                this.btnConfigManager.Visible = false;
                this.btnPaymentDebt.Visible = false;
                this.btnInOutMoney.Visible = false;
            }
        }
        #endregion

        #region method btnMain_Click
        private void btnMain_Click(object sender, EventArgs e)
        {
            this.clearControl(this.splitContainer1, "objF1");
            frmScaleHome objF1 = new frmScaleHome();
            objF1.Name = "objF1";
            objF1.TopLevel = false;
            objF1.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objF1);
            objF1.Show();
        }
        #endregion

        #region method btnPaymentDebt_Click
        private void btnPaymentDebt_Click(object sender, EventArgs e)
        {
            this.closeSerialPort();

            this.CloseMenu(1001);
            this.btnPaymentDebt.BackColor = SystemColors.Control;
            this.btnPaymentDebt.ForeColor = Color.Black;
            this.btnPaymentDebt.Enabled = false;
 
            {
                frmScaleDebtOffline objfrmScaleDebtOffline = new frmScaleDebtOffline();
                objfrmScaleDebtOffline.TopLevel = false;
                objfrmScaleDebtOffline.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmScaleDebtOffline);
                objfrmScaleDebtOffline.Show();
            }
        }
        #endregion

        #region method btnConfigManager_Click
        private void btnConfigManager_Click(object sender, EventArgs e)
        {
            this.closeSerialPort();

            this.CloseMenu(1001);
            this.btnConfigManager.BackColor = SystemColors.Control;
            this.btnConfigManager.ForeColor = Color.Black;
            this.btnConfigManager.Enabled = false;
            frmScaleConfigManegement objfrmScaleConfigManegement = new frmScaleConfigManegement();
            objfrmScaleConfigManegement.TopLevel = false;
            objfrmScaleConfigManegement.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmScaleConfigManegement);
            objfrmScaleConfigManegement.Show();
        }
        #endregion

        #region method btnScaleRepVehicles_Click
        private void btnScaleRepVehicles_Click(object sender, EventArgs e)
        {
            this.closeSerialPort();

            this.CloseMenu(1001);
            this.btnScaleRepVehicles.BackColor = SystemColors.Control;
            this.btnScaleRepVehicles.ForeColor = Color.Black;
            this.btnScaleRepVehicles.Enabled = false;
            frmScaleRepVehicles objfrmScaleRepVehicles = new frmScaleRepVehicles();
            objfrmScaleRepVehicles.TopLevel = false;
            objfrmScaleRepVehicles.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmScaleRepVehicles);
            objfrmScaleRepVehicles.Show();
        }

        private void btnScaleRepItems_Click(object sender, EventArgs e)
        {
            this.closeSerialPort();

            this.CloseMenu(1001);
            this.btnScaleRepItems.BackColor = SystemColors.Control;
            this.btnScaleRepItems.ForeColor = Color.Black;
            this.btnScaleRepItems.Enabled = false;
            frmScaleRepItems objfrmScaleRepItems = new frmScaleRepItems();
            objfrmScaleRepItems.TopLevel = false;
            objfrmScaleRepItems.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmScaleRepItems);
            objfrmScaleRepItems.Show();
        }

        private void btnScaleRepRevenueDetail_Click(object sender, EventArgs e)
        {
            this.closeSerialPort();

            this.CloseMenu(1001);
            this.btnScaleRepRevenueDetail.BackColor = SystemColors.Control;
            this.btnScaleRepRevenueDetail.ForeColor = Color.Black;
            this.btnScaleRepRevenueDetail.Enabled = false;
            frmScaleRepRevenueDetail objfrmScaleRepRevenueDetail = new frmScaleRepRevenueDetail();
            objfrmScaleRepRevenueDetail.TopLevel = false;
            objfrmScaleRepRevenueDetail.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmScaleRepRevenueDetail);
            objfrmScaleRepRevenueDetail.Show();
        }

        private void btnScaleRepRevenueGeneral_Click(object sender, EventArgs e)
        {
            this.closeSerialPort();

            this.CloseMenu(1001);
            this.btnScaleRepRevenueGeneral.BackColor = SystemColors.Control;
            this.btnScaleRepRevenueGeneral.ForeColor = Color.Black;
            this.btnScaleRepRevenueGeneral.Enabled = false;
            frmScaleRepRevenueGeneral objfrmScaleRepRevenueGeneral = new frmScaleRepRevenueGeneral();
            objfrmScaleRepRevenueGeneral.TopLevel = false;
            objfrmScaleRepRevenueGeneral.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmScaleRepRevenueGeneral);
            objfrmScaleRepRevenueGeneral.Show();
        }
        #endregion

        #region method btnScaleRepHistory_Click
        private void btnScaleRepHistory_Click(object sender, EventArgs e)
        {
            this.closeSerialPort();

            this.CloseMenu(1001);
            this.btnScaleRepHistory.BackColor = SystemColors.Control;
            this.btnScaleRepHistory.ForeColor = Color.Black;
            this.btnScaleRepHistory.Enabled = false;

           
            {
                frmScaleRepHistoryOffline objfrmScaleRepHistoryOffline = new frmScaleRepHistoryOffline();
                objfrmScaleRepHistoryOffline.TopLevel = false;
                objfrmScaleRepHistoryOffline.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmScaleRepHistoryOffline);
                objfrmScaleRepHistoryOffline.Show();
            }
        }
        #endregion

        #region method closeSerialPort
        private void closeSerialPort()
        {
            if (frmScaleOffline.objSerialPort != null)
            {
                if (frmScaleOffline.objSerialPort.IsOpen)
                {
                    frmScaleOffline.objSerialPort.Close();
                }
            }
        }
        #endregion

        #region method btnInOutMoney_Click
        private void btnInOutMoney_Click(object sender, EventArgs e)
        {
            this.closeSerialPort();

            this.CloseMenu(1001);
            this.btnInOutMoney.BackColor = SystemColors.Control;
            this.btnInOutMoney.ForeColor = Color.Black;
            this.btnInOutMoney.Enabled = false;

           
            {
                frmScaleInOutMoneyOffline objfrmScaleInOutMoneyOffline = new frmScaleInOutMoneyOffline();
                objfrmScaleInOutMoneyOffline.TopLevel = false;
                objfrmScaleInOutMoneyOffline.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmScaleInOutMoneyOffline);
                objfrmScaleInOutMoneyOffline.Show();
            }
        }
        #endregion

        #region method btnScaleRepSync_Click
        private void btnScaleRepSync_Click(object sender, EventArgs e)
        {
            var tb = this.objScale.checkMineralCode();

            if (tb.Rows.Count > 0)
            {
                MessageBox.Show(
                    "Một số hàng hóa chưa được gán loại khoáng sản. Vui lòng vào Danh mục hàng hóa để cập nhật trước khi tiếp tục.",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            this.closeSerialPort();

            this.CloseMenu(1001);
            //this.btnScaleRepSync.BackColor = SystemColors.Control;
            //this.btnScaleRepSync.ForeColor = Color.Black;
            this.btnScaleRepSync.Enabled = true;

          
            {
                frmScaleRepSync objfrmScaleRepSync = new frmScaleRepSync();
                objfrmScaleRepSync.TopLevel = false;
                objfrmScaleRepSync.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmScaleRepSync);
                objfrmScaleRepSync.Show();
            }
        }
        #endregion
    }
}
