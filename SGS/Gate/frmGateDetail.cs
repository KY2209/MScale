using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS.Gate
{
    public partial class frmGateDetail : Form
    {
        #region declare objects
        private SGS.Models.Report objReport = new Models.Report();
        public int id = 0;
        #endregion

        public frmGateDetail()
        {
            InitializeComponent();
        }

        private void frmGateDetail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                this.btnPrintBill.PerformClick();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.btnClose.PerformClick();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmGateDetail_Load(object sender, EventArgs e)
        {
            DataTable objTableDetail = this.objReport.getdetail(this.id);

            if (objTableDetail.Rows.Count > 0)
            {
                string image1 = this.objReport.rootImg + objTableDetail.Rows[0]["imageUrl"].ToString();
                Uri imageUri1 = null;

                if (image1 != "")
                {
                    imageUri1 = new Uri(image1);
                    this.pictureBox1.ImageLocation = image1;
                }
            }
            else
            {
                pictureBox1.Image = Image.FromFile("noimg.gif");
            }

        }
    }
}
