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

namespace SGS
{
    public partial class frmMain : Form
    {
        #region declare objeccts
        public static int currForm = -1;
        public bool M_Gate = false, M_Scale = false, M_Monitor = false;
        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();
        private Company objCompany = new Company();
        private ConfigXML objConfigXML = new ConfigXML();
        #endregion

        #region method frmMain
        public frmMain()
        {
            this.M_Gate = bool.Parse(this.objConfigXMLSystem.GetKey("Gate"));
            this.M_Scale = bool.Parse(this.objConfigXMLSystem.GetKey("Scale"));
            this.M_Monitor = true;// bool.Parse(this.objConfigXMLSystem.GetKey("Monitor"));

            InitializeComponent();

            int x_offset = this.btnDir.Location.X;

          

            if (this.M_Scale)
            {
                this.btnScale.Visible = true;
                this.btnScale.Location = new Point(x_offset + this.btnScale.Width + 1, 0);
                x_offset = x_offset + this.btnScale.Width + 1;
            }
            else
            {
                this.btnScale.Visible = false;
            }

          
        }
        #endregion

        #region method frmMain_Load
        private void frmMain_Load(object sender, EventArgs e)
        {
            this.Height = Screen.PrimaryScreen.WorkingArea.Height;
            this.Width = Screen.PrimaryScreen.WorkingArea.Width;
            this.Location = Screen.PrimaryScreen.WorkingArea.Location;

            this.clearControl(this.splitContainer1, "objF1");
            frmHome objF1 = new frmHome();
            objF1.Name = "objF1";
            objF1.TopLevel = false;
            objF1.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objF1);
            objF1.Show();

             
            {
                Account_Offline objAccount_Offline = new Account_Offline();
                DataTable objTableCompanyInfo = new DataTable();
                objTableCompanyInfo = objAccount_Offline.getCompanyInfo();
                if (objTableCompanyInfo.Rows.Count > 0)
                {
                    Common.companyCode = objTableCompanyInfo.Rows[0]["Code"].ToString().Trim();
                    Common.companyName = objTableCompanyInfo.Rows[0]["Name"].ToString().Trim();
                    Common.address = objTableCompanyInfo.Rows[0]["Address"].ToString().Trim();
                    Common.phone = objTableCompanyInfo.Rows[0]["Phone"].ToString().Trim();
                    Common.email = objTableCompanyInfo.Rows[0]["Email"].ToString().Trim();
                    Common.note = objTableCompanyInfo.Rows[0]["Note"].ToString().Trim();
                }
            }

            Common.configVal = this.objConfigXML?.GetKey("lamtronm3");

        }
        #endregion

        #region method CloseMenu
        private void CloseMenu(int tmpIndex)
        {
            //try
            //{
            //    frmMain.currForm = tmpIndex;
            //    frmMain objMain = (frmMain)this.splitContainer1.Panel2.Controls[0];
            //    objMain.Close();
            //}
            //catch
            //{
            //    this.clearControl(this.splitContainer1, "objF1");
            //}
            try
            {
                if (this.splitContainer1.Panel2.Controls.Count > 0)
                {
                    var oldControl = this.splitContainer1.Panel2.Controls[0];
                    string controlType = oldControl.GetType().FullName;
                    bool isCleanupDirect = oldControl is ICameraCleanup;

                    // Trường hợp 1: Control cũ chính là form camera
                    if (oldControl is ICameraCleanup cameraForm)
                    {
                        cameraForm.StopLive();
                    }
                    

                    // Sau cleanup, đóng control cũ
                    if (oldControl is Form form)
                    {
                        form.Close();
                        form.Dispose();
                    }
                    else
                    {
                        oldControl.Dispose();
                    }
                }

                // Ghi lại form hiện tại
                frmMain.currForm = tmpIndex;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cleanup: " + ex.Message);
                this.clearControl(this.splitContainer1, "objF1");
            }
        }
        IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                yield return ctrl;

                foreach (var child in GetAllControls(ctrl))
                    yield return child;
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

        #region method btnSystem_Click
        private void btnSystem_Click(object sender, EventArgs e)
        {
            this.CloseMenu(1001);
            this.btnSystem.BackColor = System.Drawing.Color.FromArgb(111, 0, 255);
            this.btnDir.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScale.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            frmSystemMain objfrmSystemMain = new frmSystemMain();
            objfrmSystemMain.TopLevel = false;
            objfrmSystemMain.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmSystemMain);
            objfrmSystemMain.Show();
        }
        #endregion

        #region method btnDir_Click
        private void btnDir_Click(object sender, EventArgs e)
        {
            this.CloseMenu(1001);
            this.btnSystem.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnDir.BackColor = System.Drawing.Color.FromArgb(111, 0, 255);
            this.btnScale.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            frmDirMain objfrmDirMain = new frmDirMain();
            objfrmDirMain.TopLevel = false;
            objfrmDirMain.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmDirMain);
            objfrmDirMain.Show();
        }
        #endregion

        #region method btnGate_Click
        private void btnGate_Click(object sender, EventArgs e)
        {
            this.CloseMenu(1001);
            this.btnSystem.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnDir.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScale.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            frmGateMain objfrmGateMain = new frmGateMain();
            objfrmGateMain.TopLevel = false;
            objfrmGateMain.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmGateMain);
            objfrmGateMain.Show();
        }
        #endregion

        #region method btnScale_Click
        private void btnScale_Click(object sender, EventArgs e)
        {
            this.CloseMenu(1001);
            this.btnSystem.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnDir.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScale.BackColor = System.Drawing.Color.FromArgb(111, 0, 255); 
            frmScaleMain objfrmScaleMain = new frmScaleMain();
            objfrmScaleMain.TopLevel = false;
            objfrmScaleMain.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmScaleMain);
            objfrmScaleMain.Show();
        }
        #endregion

        #region method btnMonitor_Click
        private void btnMonitor_Click(object sender, EventArgs e)
        {
            this.CloseMenu(1001);
            this.btnSystem.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnDir.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScale.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            frmMonitorMain objfrmMonitorMain = new frmMonitorMain();
            objfrmMonitorMain.TopLevel = false;
            objfrmMonitorMain.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmMonitorMain);
            objfrmMonitorMain.Show();
        }
        #endregion

        #region method btnReport_Click
        private void btnReport_Click(object sender, EventArgs e)
        {
            this.CloseMenu(1001);
            this.btnSystem.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnDir.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnScale.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            frmReportsMain objfrmReportsMain = new frmReportsMain();
            objfrmReportsMain.TopLevel = false;
            objfrmReportsMain.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objfrmReportsMain);
            objfrmReportsMain.Show();
        }
        #endregion

        #region method btnMin_Click
        private void btnMin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        #endregion

        #region method btnMax_Click
        private void btnMax_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }
        #endregion

        #region method btnClose_Click
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi ứng dụng không?","Xác nhận", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseBackupHelper backup = new DatabaseBackupHelper();
                backup.BackupDatabaseWithUI();
                Application.Exit();
            }    
        }

        private void frmMain_Shown(object sender, EventArgs e)
        {
            DatabaseBackupHelper backup = new DatabaseBackupHelper();
            backup.BackupDatabaseWithUI();
        }
        #endregion

        #region method frmMain_Resize
        private void frmMain_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                notifyIcon1.Visible = true;
            }
        }
        #endregion

        #region method notifyIcon1_MouseDoubleClick
        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon1.Visible = false;
        }
        #endregion
    }
}
