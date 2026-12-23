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
    public partial class frmScaleConfigManegement : Form
    {
        private ConfigXML objConfigXML = new ConfigXML();
        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();

        public frmScaleConfigManegement()
        {
            InitializeComponent();
        }

        private void frmScaleConfigManegement_Load(object sender, EventArgs e)
        {
            try
            {
                this.ckbAutoScale.Checked = bool.Parse(this.objConfigXML.GetKey("AutoScale"));
                this.cbkUserDebtAndPayment.Checked = bool.Parse(this.objConfigXML.GetKey("UserDebtAndPayment"));
                this.ckbUserScaleChange.Checked = bool.Parse(this.objConfigXML.GetKey("UserScaleChange"));

                this.ckbSendNotifiWhenChangeConfig.Checked = bool.Parse(this.objConfigXML.GetKey("SendNotifiWhenChangeConfig"));
                this.ckbSendNotifiWhenScaleComplete.Checked = bool.Parse(this.objConfigXML.GetKey("SendNotifiWhenScaleComplete"));

                this.cbbScaleBillType.SelectedIndex = int.Parse(this.objConfigXML.GetKey("ScaleBillType"));

                this.ckbPrintNotView.Checked = bool.Parse(this.objConfigXML.GetKey("PrintNotView"));
                this.nudNumCopies.Value = decimal.Parse(this.objConfigXML.GetKey("NumCopies"));

                this.cbbType.SelectedIndex = int.Parse(this.objConfigXML.GetKey("TypeScale"));

                this.ckbPrintNoControl.Checked = bool.Parse(this.objConfigXML.GetKey("PrintNoControl"));

                this.ckbScaleOneTimes.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleOneTimes"));
                this.cbkImpurity.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("UseImpurity"));

                this.ckbRecommend.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("RecommendAuto")); 
            }
            catch
            {

            }
        }

        private void frmScaleConfigManegement_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void btnSaveManagerment1_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXML.UpdateKey("AutoScale", this.ckbAutoScale.Checked.ToString());
                objConfigXML.UpdateKey("UserDebtAndPayment", this.cbkUserDebtAndPayment.Checked.ToString());
                objConfigXML.UpdateKey("UserScaleChange", this.ckbUserScaleChange.Checked.ToString());
                objConfigXML.UpdateKey("TypeScale", this.cbbType.SelectedIndex.ToString());
                objConfigXMLSystem.UpdateKey("ScaleOneTimes", this.ckbScaleOneTimes.Checked.ToString());
                Common.ScaleOneTimes = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleOneTimes"));

                objConfigXMLSystem.UpdateKey("UseImpurity", this.cbkImpurity.Checked.ToString());
                Common.UseImpurity = bool.Parse(this.objConfigXMLSystem.GetKey("UseImpurity"));

                objConfigXMLSystem.UpdateKey("RecommendAuto", this.ckbRecommend.Checked.ToString());
                Common.RecommendAuto = bool.Parse(this.objConfigXMLSystem.GetKey("RecommendAuto"));

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveToMobileApp_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXML.UpdateKey("SendNotifiWhenChangeConfig", this.ckbSendNotifiWhenChangeConfig.Checked.ToString());
                objConfigXML.UpdateKey("SendNotifiWhenScaleComplete", this.ckbSendNotifiWhenScaleComplete.Checked.ToString());
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveBill_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXML.UpdateKey("ScaleBillType", this.cbbScaleBillType.SelectedIndex.ToString());
                objConfigXML.UpdateKey("PrintNoControl", this.ckbPrintNoControl.Checked.ToString());
                objConfigXML.UpdateKey("PrintNotView", this.ckbPrintNotView.Checked.ToString());
                objConfigXML.UpdateKey("NumCopies", this.nudNumCopies.Value.ToString());
                Common.ScaleBillType = short.Parse(this.objConfigXML.GetKey("ScaleBillType"));
                Common.PrintNoControl = bool.Parse(this.objConfigXML.GetKey("PrintNoControl"));
                Common.PrintNotView = bool.Parse(this.objConfigXML.GetKey("PrintNotView"));
                Common.NumCopies = short.Parse(this.objConfigXML.GetKey("NumCopies"));
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception Ex)
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
