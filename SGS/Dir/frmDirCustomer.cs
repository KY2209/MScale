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

namespace SGS.Dir
{
    public partial class frmDirCustomer : Form
    {
        #region declare objects
        private List<Customer> objListCustomer = new List<Customer>();
        private Customer_Offline objCustomer_Offline = new Customer_Offline();
        private int currIndex = 0;
        #endregion

        #region method frmDirCustomer
        public frmDirCustomer()
        {
            InitializeComponent();
        }
        #endregion-

        #region method frmDirCustomer_Load
        private void frmDirCustomer_Load(object sender, EventArgs e)
        {
            this.getData_Offline();
        }
        #endregion

        #region method frmDirCustomer_KeyDown
        private void frmDirCustomer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        #endregion

       

        #region method getData_Offline
        private void getData_Offline()
        {
            DataTable objTable = this.objCustomer_Offline.getCustomer();
            this.dgvCustomer.AutoGenerateColumns = false;
            this.dgvCustomer.DataSource = objTable;
        }
        #endregion

        #region method dgvCustomer_CellEnter
        private void dgvCustomer_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.currIndex = e.RowIndex;
            this.objCustomer_Offline.id = int.Parse(this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerid"].Value.ToString());
            this.txtCode.Text = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerCode"].Value.ToString();
            this.txtName.Text = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerName"].Value.ToString();
            this.txtAddress.Text = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerAddress"].Value.ToString();
            this.txtPhone.Text = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerPhone"].Value.ToString();
            this.txtEmail.Text = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerEmail"].Value.ToString();
            this.txtBankAccount.Text = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerBankAccount"].Value.ToString();
            this.txtDebtFirst.Text = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerDebtFirst"].Value.ToString();
            this.txtNote.Text = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerNote"].Value.ToString();

            try
            {
                ckbDVKT.Checked = bool.Parse(this.dgvCustomer.Rows[this.currIndex].Cells[clmDVKT.Name].Value.ToString());
            }
            catch { ckbDVKT.Checked = false; }

            this.btnEdit.Enabled = true;
        }
        #endregion

        #region method btnEdit_Click
        private void btnEdit_Click(object sender, EventArgs e)
        {
            this.grbInfo.Enabled = true;
            this.btnAdd.Enabled = false;
            this.btnEdit.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;
            this.btnDel.Enabled = true;
            this.dgvCustomer.Enabled = false;
        }
        #endregion

        #region method btnCancel_Click
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.btnAdd.Enabled = true;
            this.btnSave.Enabled = false;
            this.btnCancel.Enabled = false;
            this.grbInfo.Enabled = false;
            this.dgvCustomer.Enabled = true;

            if (this.objCustomer_Offline.id > 0)
            {
                this.btnDel.Enabled = true;
            }
            else
            {
                this.btnDel.Enabled = false;
            }
        }
        #endregion

        #region method btnSave_Click
        private void btnSave_Click(object sender, EventArgs e)
        {
           
            
            {
                var debtFirst = 0f; float.TryParse(this.txtDebtFirst.Text, out debtFirst);
                this.objCustomer_Offline.id = this.objCustomer_Offline.id;
                this.objCustomer_Offline.code = this.txtCode.Text;
                this.objCustomer_Offline.name = this.txtName.Text;
                this.objCustomer_Offline.address = this.txtAddress.Text;
                this.objCustomer_Offline.phone = this.txtPhone.Text;
                this.objCustomer_Offline.email = this.txtEmail.Text;
                this.objCustomer_Offline.bankAccount = this.txtBankAccount.Text;
                this.objCustomer_Offline.debtFirst = debtFirst;
                this.objCustomer_Offline.note = this.txtNote.Text;
                this.objCustomer_Offline.createdBy = Common.userName;
                this.objCustomer_Offline.OperatingEntity = ckbDVKT.Checked;

                string msg = this.objCustomer_Offline.updateCustomer();
                if (msg == "OK")
                {
                    this.getData_Offline();
                    this.btnAdd.Enabled = true;
                    this.btnSave.Enabled = false;
                    this.btnCancel.Enabled = false;
                    this.btnDel.Enabled = true;
                    this.grbInfo.Enabled = false;
                    this.dgvCustomer.Enabled = true;
                }
                else
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        #endregion

        #region method btnAdd_Click
        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.objCustomer_Offline.id = 0;
            this.txtCode.Text = "";
            this.txtName.Text = "";
            this.txtAddress.Text = "";
            this.txtPhone.Text = "";
            this.txtEmail.Text = "";
            this.txtBankAccount.Text = "";
            this.txtDebtFirst.Text = "0";
            this.txtNote.Text = "";

            this.grbInfo.Enabled = true;

            this.btnAdd.Enabled = false;
            this.btnEdit.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;
            this.btnDel.Enabled = false;
            this.dgvCustomer.Enabled = false;

            this.txtCode.Focus();
        }
        #endregion

        #region method btnClose_Click
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region method btnDel_Click
        private void btnDel_Click(object sender, EventArgs e)
        {
            if (this.objCustomer_Offline.id <= 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmScaleUpdateConfirm objfrmScaleUpdateConfirm = new frmScaleUpdateConfirm();
            objfrmScaleUpdateConfirm.ShowDialog();
            if (!objfrmScaleUpdateConfirm.statusOK)
            {
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string msg = this.objCustomer_Offline.deleteCustomer();

                if (msg == "OK")
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.getData_Offline();
                }
                else
                {
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
        #endregion
    }
}
