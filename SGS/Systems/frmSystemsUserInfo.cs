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

namespace SGS.Systems
{
    public partial class frmSystemsUserInfo : Form
    {
        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();
        private Account objAccount = new Account();
        private string SysA = "";

        public frmSystemsUserInfo()
        {
            InitializeComponent();
        }

        private void frmSystemsUserInfo_KeyDown(object sender, KeyEventArgs e)
        {
           if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void frmSystemsUserInfo_Load(object sender, EventArgs e)
        {
            try
            {
               
                {
                    Account_Offline objAccount_Offline = new Account_Offline();
                    DataTable objTableAccountInfo = new DataTable();
                    objTableAccountInfo = objAccount_Offline.getAccountInfo(Common.userName);
                    if (objTableAccountInfo.Rows.Count > 0)
                    {
                        this.txtUserName.Text = objTableAccountInfo.Rows[0]["UserName"].ToString().Trim();
                        this.txtFullName.Text = objTableAccountInfo.Rows[0]["FullName"].ToString().Trim();
                        this.txtDob.Text = objTableAccountInfo.Rows[0]["CreateDay"].ToString().Trim();
                        this.txtPhoneNumber.Text = objTableAccountInfo.Rows[0]["Phone"].ToString().Trim();
                        this.txtEmail.Text = objTableAccountInfo.Rows[0]["Email"].ToString().Trim();
                        this.txtCompanyCode.Text = Common.companyCode;
                    }
                }

                this.ckbSysR.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("SysR"));

                this.SysA = EncryptionDecryption.DecryptString(this.objConfigXMLSystem.GetKey("SysA"));
                this.txtSysBillOld.Text = EncryptionDecryption.DecryptString(this.objConfigXMLSystem.GetKey("SysBill"));
            }
            catch
            {

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ckbSysR_CheckedChanged(object sender, EventArgs e)
        {
            objConfigXMLSystem.UpdateKey("SysR", this.ckbSysR.Checked.ToString());
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (!Common.cloudMode)
            {
                if (this.txtOldPassword.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa nhập mật khẩu hiện tại","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.txtOldPassword.Focus();
                    return;
                }

                if (this.txtNewPassword.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa nhập mật khẩu mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.txtNewPassword.Focus();
                    return;
                }

                if (this.txtNewPasswordConfirm.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa nhập lại mật khẩu mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.txtNewPassword.Focus();
                    return;
                }

                if (this.txtNewPasswordConfirm.Text.Trim() != this.txtNewPassword.Text.Trim())
                {
                    MessageBox.Show("Bạn chưa nhập lại mật khẩu mới chính xác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.txtNewPasswordConfirm.Focus();
                    return;
                }

                Account_Offline objAccount_Offline = new Account_Offline();
                string msg = objAccount_Offline.changePassword(Common.userName, this.txtOldPassword.Text.Trim(), this.txtNewPassword.Text.Trim());
                if (msg == "OK")
                {
                    MessageBox.Show("Đổi mật khẩu thành công! Hệ thống cần được đăng nhập lại!","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show(msg,"Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSaveSysBill_Click(object sender, EventArgs e)
        {
            if (this.txtSysBillOld.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu hiện tại để sửa đơn hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtSysBillOld.Focus();
                return;
            }

            if (this.txtSysBillNew.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu mới để sửa đơn hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtSysBillNew.Focus();
                return;
            }

            if (this.txtSysBillNew.Text.Trim() != this.txtSysBillNewConfirm.Text.Trim())
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu mới để sửa đơn hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtSysBillNewConfirm.Focus();
                return;
            }

            if (this.SysA == this.txtSysBillNew.Text.Trim())
            {
                MessageBox.Show("Mật khẩu bảo vệ không thể trùng với tài khoản", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtSysBillNew.Focus();
                return;
            }

            objConfigXMLSystem.UpdateKey("SysBill", EncryptionDecryption.EncryptString(this.txtSysBillNew.Text.Trim()));
            this.txtSysBillOld.Text = this.txtSysBillNew.Text;

            MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
