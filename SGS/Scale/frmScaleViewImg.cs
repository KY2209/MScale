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
    public partial class frmScaleViewImg : Form
    {
        public PictureBox ptbImg1, ptbImg2, ptbImg3, ptbImg4;

        private void btnImg1_Click(object sender, EventArgs e)
        {
            this.ptbImg.Image = this.ptbImg1.Image;
        }

        private void btnImg2_Click(object sender, EventArgs e)
        {
            this.ptbImg.Image = this.ptbImg2.Image;
        }

        private void btnImg3_Click(object sender, EventArgs e)
        {
            this.ptbImg.Image = this.ptbImg3.Image;
        }

        private void btnImg4_Click(object sender, EventArgs e)
        {
            this.ptbImg.Image = this.ptbImg4.Image;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public frmScaleViewImg()
        {
            InitializeComponent();
        }

        private void frmScaleViewImg_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}
