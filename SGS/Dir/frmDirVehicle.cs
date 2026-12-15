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
    public partial class frmDirVehicle : Form
    {
        #region declare objects 
        public Vehicle_Offline objVehicle_Offline = new Vehicle_Offline();
        private int currIndex = 0;
        public string currVehicle = "";
        #endregion

        #region method frmDirVehicle
        public frmDirVehicle()
        {
            InitializeComponent();
        }
        #endregion

        #region method frmDirVehicle_Load
        private void frmDirVehicle_Load(object sender, EventArgs e)
        {
             
            {
                this.getData_Offline();
            }
        }
        #endregion

     

        #region method getData_Offline
        private void getData_Offline()
        {
            DataTable objTable = this.objVehicle_Offline.searchVehicle(this.txtKeyword.Text.Trim());
            this.dgvVehicle.AutoGenerateColumns = false;
            this.dgvVehicle.DataSource = objTable;
        }
        #endregion

        #region method frmDirVehicle_KeyDown
        private void frmDirVehicle_KeyDown(object sender, KeyEventArgs e)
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
                this.getData_Offline();
            }
        }
        #endregion

        #region method dgvVehicle_CellEnter
        private void dgvVehicle_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.currIndex = e.RowIndex;
            this.cbbTicketType.SelectedValue = "0";
            this.objVehicle_Offline.id = int.Parse(this.dgvVehicle.Rows[this.currIndex].Cells["dgvVehicleId"].Value.ToString());
            this.txtVehiceCode.Text = this.dgvVehicle.Rows[this.currIndex].Cells["dgvVehicleVehiceCode"].Value.ToString();
            this.txtRfidCode.Text = this.dgvVehicle.Rows[this.currIndex].Cells["dgvVehicleRfidCode"].Value.ToString();
            this.txtDriverName.Text = this.dgvVehicle.Rows[this.currIndex].Cells["dgvVehicleDriverName"].Value.ToString();
            this.txtDriverPhone.Text = this.dgvVehicle.Rows[this.currIndex].Cells["dgvVehicleDriverPhone"].Value.ToString();
            this.txtTonnageDefault.Text = this.dgvVehicle.Rows[this.currIndex].Cells["dgvVehicleTonnageDefault"].Value.ToString();
            if (this.txtTonnageDefault.Text != "")
            {
                this.txtTonnageDefault.Text = string.Format("{0:#,##0}", double.Parse(this.txtTonnageDefault.Text));
            }
            this.txtTransportationCompany.Text = this.dgvVehicle.Rows[this.currIndex].Cells["dgvCustomerTransportationCompany"].Value.ToString();
            if (this.dgvVehicle.Rows[this.currIndex].Cells["dgvVehicleTicketTypeId"].Value.ToString() != "")
            {
                this.cbbTicketType.SelectedValue = this.dgvVehicle.Rows[this.currIndex].Cells["dgvVehicleTicketTypeId"].Value.ToString();
            }
            this.btnEdit.Enabled = true;
        }
        #endregion

        #region method btnAdd_Click
        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.grbInfo.Enabled = true;

            this.objVehicle_Offline.id = 0;

            this.txtVehiceCode.Text = "";
            this.txtRfidCode.Text = "";
            this.txtDriverName.Text = "";
            this.txtDriverPhone.Text = "";
            this.txtTonnageDefault.Text = "0";
            this.txtTransportationCompany.Text = "";

            this.btnAdd.Enabled = false;
            this.btnEdit.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;
            this.btnDel.Enabled = false;
            this.dgvVehicle.Enabled = false;
            this.cbbTicketType_Search.Enabled = false;
            this.btnSearchVehicle.Enabled = false;
            this.txtKeyword.ReadOnly = true;

            this.txtVehiceCode.Focus();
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
            this.btnDel.Enabled = false;
            this.dgvVehicle.Enabled = false;
            this.cbbTicketType_Search.Enabled = false;
            this.btnSearchVehicle.Enabled = false;
            this.txtKeyword.ReadOnly = true;
        }
        #endregion

        #region method btnSave_Click
        private void btnSave_Click(object sender, EventArgs e)
        {
            
            {
                this.objVehicle_Offline.id = this.objVehicle_Offline.id;
                this.objVehicle_Offline.vehiceCode = this.txtVehiceCode.Text;
                this.objVehicle_Offline.rfidCode = this.txtRfidCode.Text;
                this.objVehicle_Offline.driverName = this.txtDriverName.Text;
                this.objVehicle_Offline.driverPhone = this.txtDriverPhone.Text;
                this.objVehicle_Offline.tonnageDefault = float.Parse(this.txtTonnageDefault.Text);
                this.objVehicle_Offline.transportationCompany = this.txtTransportationCompany.Text;
                this.objVehicle_Offline.createdBy = Common.userName;

                string msg = this.objVehicle_Offline.updateVehicle();
                if (msg == "OK")
                {
                    this.currVehicle = this.txtVehiceCode.Text;
                    this.getData_Offline();
                    this.btnAdd.Enabled = true;
                    this.btnSave.Enabled = false;
                    this.btnCancel.Enabled = false;
                    this.btnDel.Enabled = true;
                    this.grbInfo.Enabled = false;

                    
                }
                else
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                this.dgvVehicle.Enabled = true;
            }
        }
        #endregion

        #region method btnDel_Click
        private void btnDel_Click(object sender, EventArgs e)
        {
            if (this.objVehicle_Offline.id <= 0)
            {
                MessageBox.Show("Vui lòng chọn xe cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                string msg = this.objVehicle_Offline.deleteVehicle();

                if (msg == "OK")
                {
                    MessageBox.Show("Xóa xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.getData_Offline();
                }
                else
                {
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        #endregion

        #region method btnCancel_Click
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.currVehicle = "";
            this.btnAdd.Enabled = true;
            this.btnSave.Enabled = false;
            this.btnCancel.Enabled = false;
            this.grbInfo.Enabled = false;
            this.dgvVehicle.Enabled = true;
            this.cbbTicketType_Search.Enabled = true;
            this.btnSearchVehicle.Enabled = true;
            this.txtKeyword.ReadOnly = false;

            if (this.objVehicle_Offline.id > 0)
            {
                this.btnDel.Enabled = true;
            }
            else
            {
                this.btnDel.Enabled = false;
            }
        }
        #endregion

        #region method btnClose_Click
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region method btnSearchVehicle_Click
        private void btnSearchVehicle_Click(object sender, EventArgs e)
        {
            this.getData_Offline();
        }
        #endregion

        #region method txtTonnageDefault_Leave
        private void txtTonnageDefault_Leave(object sender, EventArgs e)
        {
            this.txtTonnageDefault.Text = string.Format("{0:#,##0}", double.Parse(this.txtTonnageDefault.Text));
        }
        #endregion

     

        #region method dgvVehicle_DoubleClick
        private void dgvVehicle_DoubleClick(object sender, DataGridViewCellEventArgs e)
        { 

            var vehicleId = int.Parse(this.dgvVehicle.Rows[e.RowIndex].Cells["dgvVehicleId"].Value.ToString());
            var vehicleCode = (this.dgvVehicle.Rows[e.RowIndex].Cells["dgvVehicleVehiceCode"].Value.ToString());
            frmConfigRfid frmConfigRfid = new frmConfigRfid(vehicleId, vehicleCode);
            frmConfigRfid.ShowDialog();
        }
        #endregion

        #region method cbbTicketType_Search_SelectedIndexChanged
        private void cbbTicketType_Search_SelectedIndexChanged(object sender, EventArgs e)
        {
             
            {
                this.getData_Offline();
            }
        }
        #endregion
    }
}
