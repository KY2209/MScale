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
    public partial class frmReportsMain : Form
    {
        #region method frmReportsMain
        public frmReportsMain()
        {
            InitializeComponent();
        }
        #endregion

        #region method frmReportsMain_Load
        private void frmReportsMain_Load(object sender, EventArgs e)
        {
            this.clearControl(this.splitContainer1, "objF1");
            frmReportsHome objF1 = new frmReportsHome();
            objF1.Name = "objF1";
            objF1.TopLevel = false;
            objF1.Dock = DockStyle.Fill;
            this.splitContainer1.Panel2.Controls.Add(objF1);
            objF1.Show();
        }
        #endregion

        #region method frmReportsMain_KeyDown
        private void frmReportsMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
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
            this.btnReportsGatRepInOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnReportsGatRepInOut.ForeColor = Color.White;
            this.btnReportsGatRepInOut.Enabled = true;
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

        #region method btnReportsGatRepInOut_Click
        private void btnReportsGatRepInOut_Click(object sender, EventArgs e)
        {
            try
            {
                this.CloseMenu(1001);
                this.btnReportsGatRepInOut.BackColor = SystemColors.Control;
                this.btnReportsGatRepInOut.ForeColor = Color.Black;
                this.btnReportsGatRepInOut.Enabled = false;
                frmReportsGatRepInOut objfrmReportsGatRepInOut = new frmReportsGatRepInOut();
                objfrmReportsGatRepInOut.TopLevel = false;
                objfrmReportsGatRepInOut.Dock = DockStyle.Fill;
                this.splitContainer1.Panel2.Controls.Add(objfrmReportsGatRepInOut);
                objfrmReportsGatRepInOut.Show();
            }
            catch
            {

            }
        }
        #endregion
    }
}
