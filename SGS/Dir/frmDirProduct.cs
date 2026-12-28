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
    public partial class frmDirProduct : Form
    {
        #region declare objects 
        public Product_Offline objProduct_Offline = new Product_Offline();
        public Unit objUnit = new Unit();
        private int currIndex = 0;
        #endregion

        #region method frmDirProduct
        public frmDirProduct()
        {
            InitializeComponent();
        }
        #endregion

        #region method frmDirProduct_Load
        private void frmDirProduct_Load(object sender, EventArgs e)
        {
            
            {
                this.getUnit_Offline();
                this.getData_Offline();
            }
        }
        #endregion
 

        #region method getUnit_Offline
        private void getUnit_Offline()
        {
            Unit_Offline objUnit_Offline = new Unit_Offline();
            DataTable objTableUnitOffline = objUnit_Offline.getUnit();

            if (objTableUnitOffline.Rows.Count > 0)
            {
                DataRow objRow = objTableUnitOffline.NewRow();
                objRow["id"] = 0;
                objRow["name"] = "";
                objTableUnitOffline.Rows.InsertAt(objRow, 0);

                this.cbbUnit.DataSource = objTableUnitOffline;
                this.cbbUnit.DisplayMember = "name";
                this.cbbUnit.ValueMember = "id";
            }
        }
        #endregion

        #region method frmDirProduct_KeyDown
        private void frmDirProduct_KeyDown(object sender, KeyEventArgs e)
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
            Product_Offline objProduct_Offline = new Product_Offline();
            DataTable objTable = objProduct_Offline.getProduct();
            this.dgvProduct.AutoGenerateColumns = false;
            this.dgvProduct.DataSource = objTable;
        }
        #endregion

        #region method txtKeyword_KeyDown
        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {

        }
        #endregion

        #region method frmDirProduct
        private void btnSearchPartner_Click(object sender, EventArgs e)
        {

        }
        #endregion

        #region method btnAdd_Click
        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.grbInfo.Enabled = true;

            this.objProduct_Offline.id = 0;
            
            this.txtCode.Text = "";
            this.txtName.Text = "";
            
            if (this.cbbUnit.Items.Count > 0)
            {
                this.cbbUnit.SelectedIndex = 0;
            }

            this.txtPriceInput.Text = "0";
            this.txtPriceOutput.Text = "0";
            this.txtProportion.Text = "1";

            this.dgvProduct.Enabled = false;
            this.btnAdd.Enabled = false;
            this.btnEdit.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;
            this.btnDel.Enabled = true;
        }
        #endregion

        #region method btnEdit_Click
        private void btnEdit_Click(object sender, EventArgs e)
        {
            this.grbInfo.Enabled = true;

            this.dgvProduct.Enabled = false;
            this.btnAdd.Enabled = false;
            this.btnEdit.Enabled = false;
            this.btnSave.Enabled = true;
            this.btnCancel.Enabled = true;
            this.btnDel.Enabled = true;
        }
        #endregion

        #region method btnSave_Click
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (this.txtName.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên hàng hóa.","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(this.txtPriceInput?.Text))
            {
                MessageBox.Show("Giá nhập không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtPriceInput?.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(this.txtPriceOutput?.Text))
            {
                MessageBox.Show("Giá xuất không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtPriceOutput?.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(this.txtProportion?.Text))
            {
                MessageBox.Show("Tỷ lệ không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtProportion?.Focus();
                return;
            }

            if (this.cbbUnit.SelectedIndex == 0)
            {
                MessageBox.Show("Bạn chưa chọn đơn vị tính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.cbbUnit.Focus();
                return;
            }
            if (this.cbbMineral.SelectedIndex == -1 ||  string.IsNullOrEmpty(this.cbbMineral.Text))
            {
                MessageBox.Show("Bạn chưa chọn loại khoáng sản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.cbbMineral.Focus();
                return;
            }

            try
            {
               
                {
                    this.objProduct_Offline.id = this.objProduct_Offline.id;
                    this.objProduct_Offline.code = this.txtCode.Text;
                    this.objProduct_Offline.name = this.txtName.Text;
                    var typeProduct = 0; int.TryParse(this.txtTypeProduct.Text, out typeProduct);
                    if (this.cbbUnit.SelectedValue != null)
                    {
                        this.objProduct_Offline.unitId = int.Parse(this.cbbUnit.SelectedValue.ToString());
                    }
                    this.objProduct_Offline.unitName = this.cbbUnit.Text;
                    this.objProduct_Offline.priceInput = float.Parse(this.txtPriceInput.Text);
                    this.objProduct_Offline.priceOutput = float.Parse(this.txtPriceOutput.Text);
                    this.objProduct_Offline.proportion = float.Parse(this.txtProportion.Text);
                    this.objProduct_Offline.typeProduct = typeProduct.ToString();
                    this.objProduct_Offline.createdBy = Common.userName;

                    if (!string.IsNullOrEmpty(this.cbbMineral.Text))
                    {
                        this.objProduct_Offline.MineralCode = this.cbbMineral.Text.Trim();
                    }

                    string msg = this.objProduct_Offline.updateProduct();
                    if (msg == "OK")
                    {
                        this.getData_Offline();
                        this.btnAdd.Enabled = true;
                        this.btnSave.Enabled = false;
                        this.btnCancel.Enabled = false;
                        this.btnDel.Enabled = true;
                        this.grbInfo.Enabled = false;
                        this.dgvProduct.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message,"Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region method btnDel_Click
        private void btnDel_Click(object sender, EventArgs e)
        {
            if (this.objProduct_Offline.id <= 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                string msg = this.objProduct_Offline.deleteProduct();

                if (msg == "OK")
                {
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            this.btnAdd.Enabled = true;
            this.btnSave.Enabled = false;
            this.btnCancel.Enabled = false;
            this.grbInfo.Enabled = false;
            this.dgvProduct.Enabled = true;

            if (this.objProduct_Offline.id > 0)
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

        #region method dgvProduct_CellEnter
        private void dgvProduct_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.currIndex = e.RowIndex;
            this.objProduct_Offline.id = int.Parse(this.dgvProduct.Rows[this.currIndex].Cells["dgvProductId"].Value.ToString());
            this.txtCode.Text = this.dgvProduct.Rows[this.currIndex].Cells["dgvProductCode"].Value.ToString();
            this.txtName.Text = this.dgvProduct.Rows[this.currIndex].Cells["dgvProductName"].Value.ToString();
            this.cbbUnit.SelectedValue = this.dgvProduct.Rows[this.currIndex].Cells["dgvProductUnitId"].Value.ToString();
            this.txtPriceInput.Text = this.dgvProduct.Rows[this.currIndex].Cells["dgvProducPriceInput"].Value.ToString();
            this.txtPriceInput.Text = string.Format("{0:#,##0}", double.Parse(this.txtPriceInput.Text));
            this.txtPriceOutput.Text = this.dgvProduct.Rows[this.currIndex].Cells["dgvProductPriceOutput"].Value.ToString();
            this.txtPriceOutput.Text = string.Format("{0:#,##0}", double.Parse(this.txtPriceOutput.Text));
            this.txtProportion.Text = this.dgvProduct.Rows[this.currIndex].Cells["dgvProducProportion"].Value.ToString();
            this.txtTypeProduct.Text = this.dgvProduct.Rows[this.currIndex].Cells["dgvProducTypeProduct"].Value.ToString();

            string target = this.dgvProduct.Rows[this.currIndex].Cells[clmMineralCode.Name].Value.ToString();
            int idx = cbbMineral.FindStringExact(target);
            if (idx >= 0)
            {
                cbbMineral.SelectedIndex = idx;
            }
            else
            {
                cbbMineral.SelectedIndex = -1; // hoặc giữ nguyên tùy nghiệp vụ
            }
            this.btnEdit.Enabled = true;
        }
        #endregion

        #region method txtPriceInput_Leave
        private void txtPriceInput_Leave(object sender, EventArgs e)
        {
            this.txtPriceInput.Text = string.Format("{0:#,##0}", double.Parse(this.txtPriceInput.Text));
        }
        #endregion

        #region method txtPriceOutput_Leave
        private void txtPriceOutput_Leave(object sender, EventArgs e)
        {
            this.txtPriceOutput.Text = string.Format("{0:#,##0}", double.Parse(this.txtPriceOutput.Text));
        }
        #endregion

        #region method btnGetLicensePlate_Click
        private void btnGetLicensePlate_Click(object sender, EventArgs e)
        {
            if (this.txtUnitName.Text.Trim() != "")
            {
               
                {
                    Unit_Offline objUnit_Offline = new Unit_Offline();
                    objUnit_Offline.id = 0;
                    objUnit_Offline.code = "";
                    objUnit_Offline.name = this.txtUnitName.Text.Trim();
                    objUnit_Offline.createdBy = Common.userName;
                    string msg = objUnit_Offline.updateUnit();
                    if (msg == "OK")
                    {
                        this.txtUnitName.Text = "";
                        this.getUnit_Offline();
                    }
                    else
                    {
                        MessageBox.Show(msg, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        #endregion

        private void dgvProduct_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.objProduct_Offline.id = int.Parse(this.dgvProduct.Rows[e.RowIndex].Cells["dgvProductId"].Value.ToString());
            this.objProduct_Offline.name = this.dgvProduct.Rows[e.RowIndex].Cells["dgvProductName"].Value.ToString();
            this.Close();
        }
    }
}
