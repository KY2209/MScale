using SGS.Models;
using SGS.Systems;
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
    public partial class frmSystemMain : Form
    {
        public frmSystemMain()
        {
            InitializeComponent();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            try
            {
                this.CloseMenu(1001);
                this.btnUser.BackColor = SystemColors.Control;
                this.btnUser.ForeColor = Color.Black;
                this.btnUser.Enabled = false;
                frmSystemsUserInfo objfrmSystemsUserInfo = new frmSystemsUserInfo();
                objfrmSystemsUserInfo.TopLevel = false;
                objfrmSystemsUserInfo.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmSystemsUserInfo);
                objfrmSystemsUserInfo.Show();
            }
            catch
            {

            }
        }

        private void btnUserGroup_Click(object sender, EventArgs e)
        {

        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            try
            {
                this.CloseMenu(1001);
                this.btnConfig.BackColor = SystemColors.Control;
                this.btnConfig.ForeColor = Color.Black;
                this.btnConfig.Enabled = false;
                frmSystemsConfig objfrmSystemsConfig = new frmSystemsConfig();
                objfrmSystemsConfig.TopLevel = false;
                objfrmSystemsConfig.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmSystemsConfig);
                objfrmSystemsConfig.Show();
            }
            catch
            {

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

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi ứng dụng không?","Xác nhận",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void frmSystemMain_Load(object sender, EventArgs e)
        {
            this.clearControl(this.splitContainer1, "objF1");
            frmSystemsHome objF1 = new frmSystemsHome();
            objF1.Name = "objF1";
            objF1.TopLevel = false;
            objF1.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objF1);
            objF1.Show();

            if (Common.userName.Contains("_can"))
            {
                this.btnUser.Visible = false;
                this.btnConfig.Visible = false;
            }
        }

        private void splitContainer1_Panel2_ControlRemoved(object sender, ControlEventArgs e)
        {
            this.btnConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnConfig.ForeColor = Color.White;
            this.btnConfig.Enabled = true;

            this.btnUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnUser.ForeColor = Color.White;
            this.btnUser.Enabled = true;
        }
    }
}
