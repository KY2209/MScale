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
    public partial class frmSelectPartner : Form
    { 
        public Customer_Offline objCustomerOffline = new Customer_Offline();
        private int currIndex = 0;
        public bool isDVKT=false;
        private List<Customer> objListCustomer = new List<Customer>();

        public frmSelectPartner()
        {
            InitializeComponent();
        }

        private void frmSelectPartner_Load(object sender, EventArgs e)
        {
            this.getData();
        }

        private void dgvCustomer_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.objCustomerOffline.id = int.Parse(this.dgvCustomer.Rows[e.RowIndex].Cells["dgvCustomerid"].Value.ToString());
            this.objCustomerOffline.name = this.dgvCustomer.Rows[e.RowIndex].Cells["dgvCustomerName"].Value.ToString();
            this.objCustomerOffline.address = this.dgvCustomer.Rows[e.RowIndex].Cells["dgvCustomerAddress"].Value.ToString();
            this.objCustomerOffline.phone = this.dgvCustomer.Rows[e.RowIndex].Cells["dgvCustomerPhone"].Value.ToString();
            this.Close();
        }

        private void frmSelectPartner_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.objCustomerOffline.id = 0;
                this.objCustomerOffline.name = "";
                this.objCustomerOffline.address = "";
                this.Close();
            }
        }

        private void dgvCustomer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    this.objCustomerOffline.id = int.Parse(this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerid"].Value.ToString());
                    this.objCustomerOffline.name = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerName"].Value.ToString();
                    this.objCustomerOffline.address = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerAddress"].Value.ToString();
                    this.objCustomerOffline.phone = this.dgvCustomer.Rows[this.currIndex].Cells["dgvCustomerPhone"].Value.ToString();
                    this.Close();
                }
                catch
                {

                }
                e.Handled = true;
            }
        }

        private void dgvCustomer_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.currIndex = e.RowIndex;
        }

        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && this.txtKeyword.Text.Trim() != "")
            {
                this.btnSearchPartner.PerformClick();
            }
            else if (e.KeyCode == Keys.Down)
            {
                this.dgvCustomer.Focus();
            }
        }

        private void btnSearchPartner_Click(object sender, EventArgs e)
        {
            this.getData();
        }

        private void getData()
        {
             
            {
                DataTable objTable = this.objCustomerOffline.getCustomer(isDVKT);
                this.dgvCustomer.AutoGenerateColumns = false;
                this.dgvCustomer.DataSource = objTable;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.objCustomerOffline.id = 0;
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

            this.txtName.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            this.grbInfo.Enabled = true;
            this.btnAdd.Enabled = false;
            this.btnEdit.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;
            this.btnDel.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string statusCode = "";

            this.objCustomerOffline.code = this.txtCode.Text;
            this.objCustomerOffline.name = this.txtName.Text;
            this.objCustomerOffline.address = this.txtAddress.Text;
            this.objCustomerOffline.phone = this.txtPhone.Text;
            this.objCustomerOffline.email = this.txtEmail.Text;
            this.objCustomerOffline.bankAccount = this.txtBankAccount.Text;
            this.objCustomerOffline.debtFirst = 0;
            this.objCustomerOffline.note = this.txtNote.Text;
            this.objCustomerOffline.OperatingEntity = ckbDVKT.Checked;

            if (this.objCustomerOffline.id == 0)
            {
                  statusCode = this.objCustomerOffline.updateCustomer();
                if (statusCode == "OK")
                {
                    this.getData();
                    this.btnAdd.Enabled = true;
                    this.btnSave.Enabled = false;
                    this.btnCancel.Enabled = false;
                    this.btnDel.Enabled = true;
                    this.grbInfo.Enabled = false;
                }
            }
            else
            {
                statusCode = this.objCustomerOffline.updateCustomer();
                if (statusCode == "OK")
                {
                    this.getData();
                    this.btnAdd.Enabled = true;
                    this.btnSave.Enabled = false;
                    this.btnCancel.Enabled = false;
                    this.btnDel.Enabled = true;
                    this.grbInfo.Enabled = false;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.btnAdd.Enabled = true;
            this.btnSave.Enabled = false;
            this.btnCancel.Enabled = false;
            this.grbInfo.Enabled = false;
            if (this.objCustomerOffline.id > 0)
            {
                this.btnDel.Enabled = true;
            }
            else
            {
                this.btnDel.Enabled = false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.objCustomerOffline.id = 0;
            this.objCustomerOffline.name = "";
            this.objCustomerOffline.address = "";
            this.Close();
        }

        private void frmSelectPartner_Shown(object sender, EventArgs e)
        {
            if (isDVKT)
            {
                this.Text = "Chọn đơn vị khai thác";
            }
        }
    }
}
