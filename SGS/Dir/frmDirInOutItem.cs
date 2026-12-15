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

namespace SGS.Dir
{
    public partial class frmDirInOutItem : Form
    {
        #region declare objects
        public CategoryPayment objCategoryPayment = new CategoryPayment();
        public CategoryPayment_Offline objCategoryPayment_Offline = new CategoryPayment_Offline();
        private List<CategoryPayment> objListCategoryPayment = new List<CategoryPayment>();
        private int currIndex = 0;
        #endregion

        #region method frmDirInOutItem
        public frmDirInOutItem()
        {
            InitializeComponent();
        }
        #endregion

        #region method getData
        private void getData()
        {
            int TypeId = -1;
            if (this.cbbTypeIdSearch.SelectedIndex != 0)
            {
                TypeId = this.cbbTypeIdSearch.SelectedIndex;
            }
            DataTable objTable = this.objCategoryPayment.getCategoryPayment(this.txtKeyword.Text, TypeId, ref objListCategoryPayment);
            this.dgvDirInOutItem.AutoGenerateColumns = false;
            this.dgvDirInOutItem.DataSource = objTable;
        }
        #endregion

        #region method getData_Offline
        private void getData_Offline()
        {
            int TypeId = -1;
            if (this.cbbTypeIdSearch.SelectedIndex != 0)
            {
                TypeId = this.cbbTypeIdSearch.SelectedIndex;
            }
            DataTable objTable = this.objCategoryPayment_Offline.getCategoryPayment(TypeId);
            this.dgvDirInOutItem.AutoGenerateColumns = false;
            this.dgvDirInOutItem.DataSource = objTable;
        }
        #endregion

        #region method frmDirInOutItem_Load
        private void frmDirInOutItem_Load(object sender, EventArgs e)
        {
            this.cbbTypeIdSearch.SelectedIndex = 0;
            this.cbbTypeId.SelectedIndex = 0;

            
            {
                this.getData_Offline();
            }
        }
        #endregion

        #region method frmDirInOutItem_KeyDown
        private void frmDirInOutItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        #endregion

        #region method txtKeyword_KeyDown
        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                 
                {
                    this.getData_Offline();
                }
            }
        }
        #endregion

        #region method btnSearchPartner_Click
        private void btnSearchPartner_Click(object sender, EventArgs e)
        {
            this.getData();
        }
        #endregion

        #region method dgvDirInOutItem_CellEnter
        private void dgvDirInOutItem_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.currIndex = e.RowIndex;
            this.objCategoryPayment.id = int.Parse(this.dgvDirInOutItem.Rows[this.currIndex].Cells["dgvDirInOutItemId"].Value.ToString());
            this.txtCode.Text = this.dgvDirInOutItem.Rows[this.currIndex].Cells["dgvDirInOutItemCode"].Value.ToString();
            this.txtName.Text = this.dgvDirInOutItem.Rows[this.currIndex].Cells["dgvDirInOutItemName"].Value.ToString();
            this.cbbTypeId.SelectedIndex = int.Parse(this.dgvDirInOutItem.Rows[this.currIndex].Cells["dgvDirInOutItemTypeId"].Value.ToString());
            this.txtNote.Text = this.dgvDirInOutItem.Rows[this.currIndex].Cells["dgvDirInOutItemNote"].Value.ToString();
            this.btnEdit.Enabled = true;
        }
        #endregion

        #region method btnAdd_Click
        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.dgvDirInOutItem.Enabled = false;
            this.objCategoryPayment.id = 0;
            this.grbInfo.Enabled = true;

            this.txtCode.Text = "";
            this.txtName.Text = "";
            this.txtNote.Text = "";

            this.txtCode.ReadOnly = false;
            this.txtName.ReadOnly = false;
            this.txtNote.ReadOnly = false;

            this.btnAdd.Enabled = false;
            this.btnEdit.Enabled = false;
            this.btnDel.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;

            this.txtName.Focus();
        }
        #endregion

        #region method btnEdit_Click
        private void btnEdit_Click(object sender, EventArgs e)
        {
            this.dgvDirInOutItem.Enabled = false;
            this.grbInfo.Enabled = true;

            this.btnAdd.Enabled = false;
            this.btnEdit.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;
            this.btnDel.Enabled = false;
        }
        #endregion

        #region method btnSave_Click
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (this.cbbTypeId.SelectedIndex == 0)
            {
                MessageBox.Show("Bạn chưa chỉ định khoản thu, chi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (this.txtName.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập tên khoản thu, chi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            {
                this.objCategoryPayment_Offline.code = this.txtCode.Text;
                this.objCategoryPayment_Offline.name = this.txtName.Text;
                this.objCategoryPayment_Offline.typeId = this.cbbTypeId.SelectedIndex;
                this.objCategoryPayment_Offline.note = this.txtNote.Text;
                this.objCategoryPayment_Offline.id = this.objCategoryPayment.id;
                this.objCategoryPayment_Offline.createdBy = Common.userName;

                string msg = this.objCategoryPayment_Offline.updateCategoryPayment();
                if (msg == "OK")
                {
                    this.getData_Offline();
                    this.btnAdd.Enabled = true;
                    this.btnSave.Enabled = false;
                    this.btnCancel.Enabled = false;
                    this.btnDel.Enabled = true;
                    this.grbInfo.Enabled = false;
                    this.dgvDirInOutItem.Enabled = true;
                }
                else
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        #endregion

        #region method btnDel_Click
        private void btnDel_Click(object sender, EventArgs e)
        {

        }
        #endregion

        #region method btnCancel_Click
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.txtCode.ReadOnly = true;
            this.txtName.ReadOnly = true;
            this.txtNote.ReadOnly = true;

            this.btnAdd.Enabled = true;
            this.btnEdit.Enabled = true;
            this.btnDel.Enabled = true;
            this.btnSave.Enabled = false;
            this.btnCancel.Enabled = false;
            this.dgvDirInOutItem.Enabled = true;
        }
        #endregion

        #region method btnClose_Click
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region method cbbTypeIdSearch_SelectedIndexChanged
        private void cbbTypeIdSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
             
            {
                this.getData_Offline();
            }
        }
        #endregion
    }
}
