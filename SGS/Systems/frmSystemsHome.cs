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
    public partial class frmSystemsHome : Form
    {
        #region declare objects
        private Account_Offline objAccount_Offline = new Account_Offline();
        #endregion

        #region method frmSystemsHome
        public frmSystemsHome()
        {
            InitializeComponent();
        }
        #endregion

        #region method frmSystemsHome_Load
        private void frmSystemsHome_Load(object sender, EventArgs e)
        {
            this.lblCompanyCode.Text = "Mã đơn vị: " + Common.companyCode;
            this.lblCompanyName.Text = "Tên đơn vị: " + Common.companyName;
            this.lblAddress.Text = "Địa chỉ giao dịch: " + Common.address;
            this.lblPhone.Text = "Số điện thoại: " + Common.phone;
            this.lblEmail.Text = "Địa chỉ Email: " + Common.email;
            if (Common.note != "")
            {
                this.lblNote.Text = "Ghi chú: " + Common.note;
            }

            if (!Common.cloudMode)
            {
                this.grbCompanyInfo.Visible = true;
                this.txtName.Text = Common.companyName;
                this.txtAddress.Text = Common.address;
                this.txtPhone.Text = Common.phone;
                this.txtEmail.Text = Common.email;
                this.btnSaveDataInfo.Focus();
            }
            else
            {
                this.grbCompanyInfo.Visible = false;
            }
        }
        #endregion

        #region method btnSaveDataInfo_Click
        private void btnSaveDataInfo_Click(object sender, EventArgs e)
        {
            string msg = this.objAccount_Offline.updateCompanyInfo(this.txtName.Text, this.txtAddress.Text, this.txtPhone.Text, this.txtEmail.Text);
            if (msg == "OK")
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
                this.lblCompanyCode.Text = "Mã đơn vị: " + Common.companyCode;
                this.lblCompanyName.Text = "Tên đơn vị: " + Common.companyName;
                this.lblAddress.Text = "Địa chỉ giao dịch: " + Common.address;
                this.lblPhone.Text = "Số điện thoại: " + Common.phone;
                this.lblEmail.Text = "Địa chỉ Email: " + Common.email;
                if (Common.note != "")
                {
                    this.lblNote.Text = "Ghi chú: " + Common.note;
                }
            }
            else
            {
                MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
