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
    public partial class frmSelectProduct : Form
    {
        public Product objProduct = new Product();

        private int currIndex = 0;
        public frmSelectProduct()
        {
            InitializeComponent();
        }

        private void frmSelectProduct_Load(object sender, EventArgs e)
        {
            DataTable objTable = this.objProduct.getProduct(this.txtKeyword.Text);
            this.dgvProduct.AutoGenerateColumns = false;
            this.dgvProduct.DataSource = objTable;
        }

        private void dgvProduct_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.objProduct.id = int.Parse(this.dgvProduct.Rows[e.RowIndex].Cells["dgvProductId"].Value.ToString());
            this.objProduct.name = this.dgvProduct.Rows[e.RowIndex].Cells["dgvProductName"].Value.ToString();
            this.objProduct.priceInput = float.Parse(this.dgvProduct.Rows[e.RowIndex].Cells["dgvProductPriceOutput"].Value.ToString());
            this.Close();
        }

        private void frmSelectProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.objProduct.id = 0;
                this.objProduct.name = "";
                this.objProduct.priceInput = 0;
                this.Close();
            }
        }

        private void dgvProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    this.objProduct.id = int.Parse(this.dgvProduct.Rows[this.currIndex].Cells["dgvProductId"].Value.ToString());
                    this.objProduct.name = this.dgvProduct.Rows[this.currIndex].Cells["dgvProductName"].Value.ToString();
                    this.objProduct.priceInput = float.Parse(this.dgvProduct.Rows[this.currIndex].Cells["dgvProductPriceOutput"].Value.ToString());
                    this.Close();
                }
                catch
                {

                }
                e.Handled = true;
            }
        }

        private void dgvProduct_CellEnter(object sender, DataGridViewCellEventArgs e)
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
                this.dgvProduct.Focus();
            }
        }

        private void btnSearchPartner_Click(object sender, EventArgs e)
        {
            DataTable objTable = this.objProduct.getProduct(this.txtKeyword.Text);
            this.dgvProduct.AutoGenerateColumns = false;
            this.dgvProduct.DataSource = objTable;
        }
    }
}
