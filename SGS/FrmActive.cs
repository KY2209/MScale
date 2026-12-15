using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS
{
    public partial class FrmActive : Form
    {
        // Thuộc tính để form chính nhận lại chuỗi key người dùng vừa nhập
        public string EnteredKey { get; private set; } = string.Empty;

        private TextBox txtMac;
        private TextBox txtKey;
        private Button btnActivate;
        private Button btnCancel;

        public FrmActive(string macPC)
        {
            InitializeComponentCustom();

            // Hiển thị mã MAC lên ô tương ứng
            txtMac.Text = macPC;
        }

        private void InitializeComponentCustom()
        {
            // Cấu hình form
            this.Text = "Kích hoạt bản quyền phần mềm";
            this.Size = new Size(460, 260);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            // 1. Tiêu đề
            Label lblTitle = new Label();
            lblTitle.Text = "KÍCH HOẠT BẢN QUYỀN";
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 204);
            lblTitle.Location = new Point(20, 15);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            // 2. Nhãn hướng dẫn mã MAC
            Label lblMacGuide = new Label();
            lblMacGuide.Text = "Mã định danh thiết bị (MAC):";
            lblMacGuide.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblMacGuide.Location = new Point(20, 50);
            lblMacGuide.AutoSize = true;
            this.Controls.Add(lblMacGuide);

            // 3. TextBox chứa mã MAC (Chỉ đọc)
            txtMac = new TextBox();
            txtMac.Location = new Point(20, 72);
            txtMac.Size = new Size(405, 23);
            txtMac.ReadOnly = true;
            txtMac.BackColor = Color.White;
            this.Controls.Add(txtMac);

            // 4. Nhãn hướng dẫn nhập Key
            Label lblKeyGuide = new Label();
            lblKeyGuide.Text = "Nhập mã kích hoạt (Key):";
            lblKeyGuide.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblKeyGuide.Location = new Point(20, 105);
            lblKeyGuide.AutoSize = true;
            this.Controls.Add(lblKeyGuide);

            // 5. TextBox để người dùng nhập Key
            txtKey = new TextBox();
            txtKey.Location = new Point(20, 127);
            txtKey.Size = new Size(405, 23);
            txtKey.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            txtKey.KeyDown += TxtKey_KeyDown;
            this.Controls.Add(txtKey);

            // 6. Nút Kích hoạt
            btnActivate = new Button();
            btnActivate.Text = "Kích hoạt";
            btnActivate.Location = new Point(235, 170);
            btnActivate.Size = new Size(90, 30);
            btnActivate.BackColor = Color.FromArgb(0, 122, 204);
            btnActivate.ForeColor = Color.White;
            btnActivate.FlatStyle = FlatStyle.Flat;
            btnActivate.Cursor = Cursors.Hand;
            btnActivate.Click += BtnActivate_Click;
            this.Controls.Add(btnActivate);

            // 7. Nút Thoát
            btnCancel = new Button();
            btnCancel.Text = "Thoát";
            btnCancel.Location = new Point(335, 170);
            btnCancel.Size = new Size(90, 30);
            btnCancel.BackColor = Color.Silver;
            btnCancel.ForeColor = Color.Black;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(btnCancel);

            // Tự động focus vào ô nhập key khi mở form
            this.Shown += (s, e) => txtKey.Focus();
        }

        private void BtnActivate_Click(object sender, EventArgs e)
        {
            string keyInput = txtKey.Text.Trim();

            if (string.IsNullOrEmpty(keyInput))
            {
                MessageBox.Show("Vui lòng nhập mã kích hoạt!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKey.Focus();
                return;
            }

            EnteredKey = keyInput;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void TxtKey_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnActivate_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}
