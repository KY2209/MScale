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
    public partial class frmScaleRepRevenueDetail : Form
    {
        public frmScaleRepRevenueDetail()
        {
            InitializeComponent();
        }

        private void frmScaleRepRevenueDetail_Load(object sender, EventArgs e)
        {

        }

        private void frmScaleRepRevenueDetail_KeyDown(object sender, KeyEventArgs e)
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

        private void btnPrintBill_Click(object sender, EventArgs e)
        {

        }
    }
}
