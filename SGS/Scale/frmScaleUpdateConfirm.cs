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
    public partial class frmScaleUpdateConfirm : Form
    {
        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();
        private string SysBill = "";
        public bool statusOK = false;

        public frmScaleUpdateConfirm()
        {
            InitializeComponent();
        }

        private void frmScaleUpdateConfirm_Load(object sender, EventArgs e)
        {
            this.SysBill = EncryptionDecryption.DecryptString(this.objConfigXMLSystem.GetKey("SysBill"));
        }

        private void frmScaleUpdateConfirm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.btnCancel.PerformClick();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (this.txtSysBill.Text.Trim() == this.SysBill.Trim())
            {
                this.statusOK = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Thông tin xác nhận không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtSysBill.Focus();
                return;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.statusOK = false;
            this.Close();
        }

        private void txtSysBill_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnOK.PerformClick();
            }
        }
    }
}
