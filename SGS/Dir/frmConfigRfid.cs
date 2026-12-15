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
    public partial class frmConfigRfid : Form
    {
        public int vehicleId = 0;
        public string vehicleCode = "";
        public VehicleRfid_Offline objVehicleRfid_Offline = new VehicleRfid_Offline();
        public Product_Offline objProduct_Offline = new Product_Offline();
        public frmConfigRfid(int _vehicleId, string _vehicleCode)
        {
            this.vehicleId = _vehicleId;
            this.vehicleCode = _vehicleCode;
            InitializeComponent();
        }
        private void getProducts()
        {
            DataTable objTableProduct = this.objProduct_Offline.getProduct();

            if (objTableProduct.Rows.Count > 0)
            {
                DataRow objRow = objTableProduct.NewRow();
                objRow["id"] = 0;
                objRow["name"] = "";
                objTableProduct.Rows.InsertAt(objRow, 0);

                this.cbbProduct.DataSource = objTableProduct;
                this.cbbProduct.DisplayMember = "name";
                this.cbbProduct.ValueMember = "id";
            }
        }
        private void getData_Offline()
        {
            VehicleRfid_Offline VehicleRfid_Offline = new VehicleRfid_Offline();
            DataTable objTable = VehicleRfid_Offline.getByVehicleId(this.vehicleId);
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.DataSource = objTable;
        }
        private void frmConfigRfid_Load(object sender, EventArgs e)
        {
            this.lbVehicleCode.Text = this.vehicleCode;
            this.getProducts();
            this.getData_Offline();
        }

        private void frmConfigRfid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.grbInfo.Enabled = true;

            this.objVehicleRfid_Offline.id = 0;

            this.txtRfidCode.Text = "";

            if (this.cbbProduct.Items.Count > 0)
            {
                this.cbbProduct.SelectedIndex = 0;
            }

            

            this.dataGridView1.Enabled = false;
            this.btnAdd.Enabled = false;
            this.btnEdit.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;
            this.btnDel.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (this.txtRfidCode.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập mã thẻ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtRfidCode.Focus();
                return;
            }

            if (this.cbbProduct.SelectedIndex == 0)
            {
                MessageBox.Show("Bạn chưa chọn hàng hóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.cbbProduct.Focus();
                return;
            }

            try
            {
                 
                {
                    this.objVehicleRfid_Offline.id = this.objVehicleRfid_Offline.id;
                    this.objVehicleRfid_Offline.vehicleId = this.vehicleId;
                    this.objVehicleRfid_Offline.vehicleCode = this.vehicleCode;
                    this.objVehicleRfid_Offline.rfidCode = this.txtRfidCode.Text;
                   
                    if (this.cbbProduct.SelectedValue != null)
                    {
                        this.objVehicleRfid_Offline.productId = int.Parse(this.cbbProduct.SelectedValue.ToString());
                        this.objVehicleRfid_Offline.productName = this.cbbProduct.GetItemText(this.cbbProduct.SelectedItem);
                    }
                    this.objVehicleRfid_Offline.createdOn = DateTime.Now;
                    this.objVehicleRfid_Offline.modifiedOn = DateTime.Now;
                    this.objVehicleRfid_Offline.createdBy = Common.userName;
                    this.objVehicleRfid_Offline.modifiedBy = Common.userName;

                    string msg = this.objVehicleRfid_Offline.update();
                    if (msg == "OK")
                    {
                        this.getData_Offline();
                        this.btnAdd.Enabled = true;
                        this.btnSave.Enabled = false;
                        this.btnCancel.Enabled = false;
                        this.btnDel.Enabled = true;
                        this.grbInfo.Enabled = false;
                        this.dataGridView1.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            this.grbInfo.Enabled = true;

            this.dataGridView1.Enabled = false;
            this.btnAdd.Enabled = false;
            this.btnEdit.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;
            this.btnDel.Enabled = false;
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            var rowIndex = e.RowIndex;
            var idRow = this.dataGridView1.Rows[rowIndex].Cells["Id"].Value.ToString();
            if (idRow == "") return;
            this.objVehicleRfid_Offline.id = int.Parse(idRow);
            this.txtRfidCode.Text = this.dataGridView1.Rows[rowIndex].Cells["RfidCode"]?.Value?.ToString();
            this.cbbProduct.SelectedValue = this.dataGridView1.Rows[rowIndex].Cells["ProductId"]?.Value?.ToString();
            
            this.btnEdit.Enabled = true;
        }
    }
}
