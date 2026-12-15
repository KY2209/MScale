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
    public partial class frmSelectVehicle : Form
    { 
        public Vehicle_Offline objVehicleOffline = new Vehicle_Offline();
        public frmSelectVehicle()
        {
            InitializeComponent();
        }

        private void frmSelectVehicle_Load(object sender, EventArgs e)
        {
             
            {
                this.getDataOffline();
            }
        }

        

        private void getDataOffline()
        {
            DataTable objTable = this.objVehicleOffline.getVehicle();
            this.dgvVehicle.AutoGenerateColumns = false;
            this.dgvVehicle.DataSource = objTable;
        }

        private void dgvCustomer_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.objVehicleOffline.id = int.Parse(this.dgvVehicle.Rows[e.RowIndex].Cells["dgvVehicleId"].Value.ToString());
            this.objVehicleOffline.vehiceCode = this.dgvVehicle.Rows[e.RowIndex].Cells["dgvVehicleVehiceCode"].Value.ToString();
            this.objVehicleOffline.driverName = this.dgvVehicle.Rows[e.RowIndex].Cells["dgvVehicleDriverName"].Value?.ToString();
            if (this.dgvVehicle.Rows[e.RowIndex].Cells["dgvVehicleTonnageDefault"].Value.ToString() != "")
            {
                this.objVehicleOffline.tonnageDefault = float.Parse(this.dgvVehicle.Rows[e.RowIndex].Cells["dgvVehicleTonnageDefault"].Value.ToString());
            }
            this.Close();
        }

        private void frmSelectVehicle_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.objVehicleOffline.id = 0;
                this.objVehicleOffline.vehiceCode = "";
                this.objVehicleOffline.tonnageDefault = 0;
                this.Close();
            }
        }

        private void btnSearchPartner_Click(object sender, EventArgs e)
        {
            DataTable objTable = this.objVehicleOffline.searchVehicle(this.txtKeyword.Text);
            this.dgvVehicle.AutoGenerateColumns = false;
            this.dgvVehicle.DataSource = objTable;
        }

        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && this.txtKeyword.Text.Trim() != "")
            {
                this.btnSearchPartner.PerformClick();
            }
            else if (e.KeyCode == Keys.Down)
            {
                this.dgvVehicle.Focus();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.grbInfo.Enabled = true;

            this.objVehicleOffline.id = 0;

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

            this.txtVehiceCode.Focus();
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

            this.objVehicleOffline.vehiceCode = this.txtVehiceCode.Text;
            this.objVehicleOffline.rfidCode = this.txtRfidCode.Text;
            this.objVehicleOffline.driverName = this.txtDriverName.Text;
            this.objVehicleOffline.driverPhone = this.txtDriverPhone.Text;
            this.objVehicleOffline.tonnageDefault = float.Parse(this.txtTonnageDefault.Text);
            this.objVehicleOffline.transportationCompany = this.txtTransportationCompany.Text;

            if (this.objVehicleOffline.id == 0)
            {
                  statusCode = this.objVehicleOffline.updateVehicle();
                if (statusCode == "OK")
                {
                    this.getDataOffline();
                    this.btnAdd.Enabled = true;
                    this.btnSave.Enabled = false;
                    this.btnCancel.Enabled = false;
                    this.btnDel.Enabled = true;
                    this.grbInfo.Enabled = false;
                }
            }
            else
            {
                statusCode =  this.objVehicleOffline.updateVehicle();
                if (statusCode == "OK")
                {
                    this.getDataOffline();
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
            if (this.objVehicleOffline.id > 0)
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
            this.objVehicleOffline.id = 0;
            this.objVehicleOffline.vehiceCode = "";
            this.objVehicleOffline.tonnageDefault = 0;
            this.Close();
        }
    }
}
