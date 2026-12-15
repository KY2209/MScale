using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SGS
{
    partial class frmLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblBrandVersion = new System.Windows.Forms.Label();
            this.pnlBrandDivider = new System.Windows.Forms.Panel();
            this.lblBrandText = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lbMac = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.lblMsg = new System.Windows.Forms.Label();
            this.lblRemember = new System.Windows.Forms.Label();
            this.ckbSysR = new System.Windows.Forms.CheckBox();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timerSync = new System.Windows.Forms.Timer(this.components);
            this.btnClose = new SGS.CloseGlyphButton();
            this.btnLogin = new SGS.ModernButton();
            this.txtPass = new SGS.ModernTextBox();
            this.txtAcc = new SGS.ModernTextBox();
            this.pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.pnlBrand.Controls.Add(this.lblBrandVersion);
            this.pnlBrand.Controls.Add(this.pnlBrandDivider);
            this.pnlBrand.Controls.Add(this.lblBrandText);
            this.pnlBrand.Controls.Add(this.picLogo);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(320, 440);
            this.pnlBrand.TabIndex = 20;
            this.pnlBrand.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBrand_Paint);
            this.pnlBrand.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frmLogin_MouseDown);
            // 
            // lblBrandVersion
            // 
            this.lblBrandVersion.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandVersion.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(211)))), ((int)(((byte)(238)))));
            this.lblBrandVersion.Location = new System.Drawing.Point(24, 300);
            this.lblBrandVersion.Name = "lblBrandVersion";
            this.lblBrandVersion.Size = new System.Drawing.Size(272, 22);
            this.lblBrandVersion.TabIndex = 3;
            this.lblBrandVersion.Text = "TÀI KHOẢN NỘI BỘ - mScale";
            this.lblBrandVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBrandVersion.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frmLogin_MouseDown);
            // 
            // pnlBrandDivider
            // 
            this.pnlBrandDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(116)))), ((int)(((byte)(166)))));
            this.pnlBrandDivider.Location = new System.Drawing.Point(96, 288);
            this.pnlBrandDivider.Name = "pnlBrandDivider";
            this.pnlBrandDivider.Size = new System.Drawing.Size(128, 1);
            this.pnlBrandDivider.TabIndex = 2;
            this.pnlBrandDivider.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frmLogin_MouseDown);
            // 
            // lblBrandText
            // 
            this.lblBrandText.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandText.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandText.ForeColor = System.Drawing.Color.White;
            this.lblBrandText.Location = new System.Drawing.Point(24, 246);
            this.lblBrandText.Name = "lblBrandText";
            this.lblBrandText.Size = new System.Drawing.Size(272, 24);
            this.lblBrandText.TabIndex = 1;
            this.lblBrandText.Text = "PHẦN MỀM QUẢN LÝ TRẠM CÂN";
            this.lblBrandText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBrandText.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frmLogin_MouseDown);
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(12, 12);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(302, 216);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            this.picLogo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frmLogin_MouseDown);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Controls.Add(this.btnClose);
            this.pnlContent.Controls.Add(this.lbMac);
            this.pnlContent.Controls.Add(this.lblModel);
            this.pnlContent.Controls.Add(this.lblMsg);
            this.pnlContent.Controls.Add(this.btnLogin);
            this.pnlContent.Controls.Add(this.lblRemember);
            this.pnlContent.Controls.Add(this.ckbSysR);
            this.pnlContent.Controls.Add(this.txtPass);
            this.pnlContent.Controls.Add(this.txtAcc);
            this.pnlContent.Controls.Add(this.pnlDivider);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(320, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(440, 440);
            this.pnlContent.TabIndex = 21;
            this.pnlContent.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlContent_MouseDown);
            // 
            // lbMac
            // 
            this.lbMac.AutoSize = true;
            this.lbMac.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbMac.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMac.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(140)))), ((int)(((byte)(190)))));
            this.lbMac.Location = new System.Drawing.Point(145, 408);
            this.lbMac.Name = "lbMac";
            this.lbMac.Size = new System.Drawing.Size(0, 13);
            this.lbMac.TabIndex = 12;
            this.lbMac.Click += new System.EventHandler(this.lbMac_Click);
            // 
            // lblModel
            // 
            this.lblModel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblModel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(152)))), ((int)(((byte)(170)))));
            this.lblModel.Location = new System.Drawing.Point(105, 353);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(190, 22);
            this.lblModel.TabIndex = 11;
            this.lblModel.Text = "Đăng nhập vào hệ thống Offline";
            this.lblModel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblModel.Click += new System.EventHandler(this.lblModel_Click);
            // 
            // lblMsg
            // 
            this.lblMsg.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            this.lblMsg.Location = new System.Drawing.Point(48, 323);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(340, 30);
            this.lblMsg.TabIndex = 10;
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRemember
            // 
            this.lblRemember.AutoSize = true;
            this.lblRemember.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblRemember.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(122)))), ((int)(((byte)(147)))));
            this.lblRemember.Location = new System.Drawing.Point(72, 235);
            this.lblRemember.Name = "lblRemember";
            this.lblRemember.Size = new System.Drawing.Size(101, 15);
            this.lblRemember.TabIndex = 9;
            this.lblRemember.Text = "Ghi nhớ thông tin";
            this.lblRemember.Click += new System.EventHandler(this.lblRemember_Click);
            // 
            // ckbSysR
            // 
            this.ckbSysR.BackColor = System.Drawing.Color.White;
            this.ckbSysR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbSysR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ckbSysR.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbSysR.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(36)))), ((int)(((byte)(59)))));
            this.ckbSysR.Location = new System.Drawing.Point(48, 235);
            this.ckbSysR.Name = "ckbSysR";
            this.ckbSysR.Size = new System.Drawing.Size(16, 16);
            this.ckbSysR.TabIndex = 2;
            this.ckbSysR.UseVisualStyleBackColor = false;
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(241)))));
            this.pnlDivider.Location = new System.Drawing.Point(48, 96);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(336, 1);
            this.pnlDivider.TabIndex = 8;
            this.pnlDivider.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frmLogin_MouseDown);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(122)))), ((int)(((byte)(147)))));
            this.lblSubtitle.Location = new System.Drawing.Point(50, 67);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(245, 15);
            this.lblSubtitle.TabIndex = 7;
            this.lblSubtitle.Text = "Vui lòng đăng nhập bằng tài khoản được cấp";
            this.lblSubtitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frmLogin_MouseDown);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(36)))), ((int)(((byte)(59)))));
            this.lblTitle.Location = new System.Drawing.Point(48, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(283, 32);
            this.lblTitle.TabIndex = 6;
            this.lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            this.lblTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frmLogin_MouseDown);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timerSync
            // 
            this.timerSync.Tick += new System.EventHandler(this.timerSync_Tick);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.GlyphColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(122)))), ((int)(((byte)(147)))));
            this.btnClose.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnClose.HoverGlyphColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            this.btnClose.Location = new System.Drawing.Point(399, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(38, 38);
            this.btnClose.TabIndex = 5;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(100)))), ((int)(((byte)(217)))));
            this.btnLogin.ColorFrom = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(100)))), ((int)(((byte)(217)))));
            this.btnLogin.ColorTo = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(76)))), ((int)(((byte)(176)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.HoverColorFrom = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(121)))), ((int)(((byte)(230)))));
            this.btnLogin.HoverColorTo = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(92)))), ((int)(((byte)(196)))));
            this.btnLogin.Location = new System.Drawing.Point(48, 269);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Radius = 8;
            this.btnLogin.Size = new System.Drawing.Size(336, 46);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "ĐĂNG NHẬP";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtPass
            // 
            this.txtPass.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(100)))), ((int)(((byte)(217)))));
            this.txtPass.BackColor = System.Drawing.Color.White;
            this.txtPass.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(228)))), ((int)(((byte)(238)))));
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(36)))), ((int)(((byte)(59)))));
            this.txtPass.Location = new System.Drawing.Point(48, 175);
            this.txtPass.Name = "txtPass";
            this.txtPass.PasswordChar = '●';
            this.txtPass.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(180)))), ((int)(((byte)(196)))));
            this.txtPass.PlaceholderText = "Mật khẩu";
            this.txtPass.Radius = 8;
            this.txtPass.Size = new System.Drawing.Size(336, 44);
            this.txtPass.TabIndex = 1;
            this.txtPass.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtPass.TextChanged += new System.EventHandler(this.txtPass_TextChanged);
            this.txtPass.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPass_KeyDown);
            // 
            // txtAcc
            // 
            this.txtAcc.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(100)))), ((int)(((byte)(217)))));
            this.txtAcc.BackColor = System.Drawing.Color.White;
            this.txtAcc.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(228)))), ((int)(((byte)(238)))));
            this.txtAcc.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAcc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(36)))), ((int)(((byte)(59)))));
            this.txtAcc.Location = new System.Drawing.Point(48, 121);
            this.txtAcc.Name = "txtAcc";
            this.txtAcc.PasswordChar = '\0';
            this.txtAcc.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(180)))), ((int)(((byte)(196)))));
            this.txtAcc.PlaceholderText = "Tài khoản";
            this.txtAcc.Radius = 8;
            this.txtAcc.Size = new System.Drawing.Size(336, 44);
            this.txtAcc.TabIndex = 0;
            this.txtAcc.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtAcc.TextChanged += new System.EventHandler(this.txtAcc_TextChanged);
            this.txtAcc.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAcc_KeyDown);
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(34)))), ((int)(((byte)(68)))));
            this.ClientSize = new System.Drawing.Size(760, 440);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlBrand);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmLogin";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập hệ thống";
            this.Load += new System.EventHandler(this.frmLogin_Load);
            this.Shown += new System.EventHandler(this.frmLogin_Shown);
            this.pnlBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private SGS.ModernButton btnLogin;
        private SGS.CloseGlyphButton btnClose;
        private System.Windows.Forms.CheckBox ckbSysR;
        private SGS.ModernTextBox txtAcc;
        private SGS.ModernTextBox txtPass;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lbMac;
        private System.Windows.Forms.Timer timerSync;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblBrandText;
        private System.Windows.Forms.Panel pnlBrandDivider;
        private System.Windows.Forms.Label lblBrandVersion;
        private System.Windows.Forms.Label lblRemember;
    }
}
