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
    public partial class frmScaleListConfig : Form
    {
        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();
        public frmScaleListConfig()
        {
            InitializeComponent();
        }

        private void frmScaleListConfig_Load(object sender, EventArgs e)
        {
            try
            {
                this.ckbScaleTimeIn.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleTimeIn"));
                this.ckbScaleWeightIn.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleWeightIn"));
                this.ckbScaleTimeOut.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleTimeOut"));
                this.ckbScaleWeightOut.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleWeightOut"));
                this.ckbScaleTotalMoney.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleTotalMoney"));
                this.ckbScaleWeightImpurity.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleWeightImpurity"));
            }
            catch
            {

            }
        }

        private void frmScaleListConfig_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            objConfigXMLSystem.UpdateKey("ScaleTimeIn", this.ckbScaleTimeIn.Checked.ToString());
            objConfigXMLSystem.UpdateKey("ScaleWeightIn", this.ckbScaleWeightIn.Checked.ToString());
            objConfigXMLSystem.UpdateKey("ScaleTimeOut", this.ckbScaleTimeOut.Checked.ToString());
            objConfigXMLSystem.UpdateKey("ScaleWeightOut", this.ckbScaleWeightOut.Checked.ToString());
            objConfigXMLSystem.UpdateKey("ScaleWeightImpurity", this.ckbScaleWeightImpurity.Checked.ToString());
            objConfigXMLSystem.UpdateKey("ScaleTotalMoney", this.ckbScaleTotalMoney.Checked.ToString());

            Common.ScaleTimeIn = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleTimeIn"));
            Common.ScaleWeightIn = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleWeightIn"));
            Common.ScaleTimeOut = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleTimeOut"));
            Common.ScaleWeightOut = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleWeightOut"));
            Common.ScaleWeightImpurity = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleWeightImpurity"));
            Common.ScaleTotalMoney = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleTotalMoney"));

            MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
