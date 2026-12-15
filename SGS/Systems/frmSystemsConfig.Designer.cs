
namespace SGS.Systems
{
    partial class frmSystemsConfig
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ckbMonitor = new System.Windows.Forms.CheckBox();
            this.ckbScale = new System.Windows.Forms.CheckBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.ckbGate = new System.Windows.Forms.CheckBox();
            this.btnSaveSystem = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSaveDataInfo = new System.Windows.Forms.Button();
            this.txtFindPathUrl = new System.Windows.Forms.Button();
            this.txtPathUrl = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPwd = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtPassOnline = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSaveAccOnlineInfor = new System.Windows.Forms.Button();
            this.txtAccOnline = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnSaveExelOnline = new System.Windows.Forms.Button();
            this.txtLinkFileExcel = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.ckbMonitor);
            this.groupBox1.Controls.Add(this.ckbScale);
            this.groupBox1.Controls.Add(this.btnClose);
            this.groupBox1.Controls.Add(this.ckbGate);
            this.groupBox1.Controls.Add(this.btnSaveSystem);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(2, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(992, 70);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin hệ thống";
            // 
            // ckbMonitor
            // 
            this.ckbMonitor.AutoSize = true;
            this.ckbMonitor.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbMonitor.Location = new System.Drawing.Point(628, 28);
            this.ckbMonitor.Name = "ckbMonitor";
            this.ckbMonitor.Size = new System.Drawing.Size(118, 19);
            this.ckbMonitor.TabIndex = 19;
            this.ckbMonitor.Text = "Quản lý giám sát";
            this.ckbMonitor.UseVisualStyleBackColor = true;
            // 
            // ckbScale
            // 
            this.ckbScale.AutoSize = true;
            this.ckbScale.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbScale.Location = new System.Drawing.Point(362, 28);
            this.ckbScale.Name = "ckbScale";
            this.ckbScale.Size = new System.Drawing.Size(118, 19);
            this.ckbScale.TabIndex = 18;
            this.ckbScale.Text = "Quản lý trạm cân";
            this.ckbScale.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(891, 21);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 30);
            this.btnClose.TabIndex = 33;
            this.btnClose.Text = "Đóng [ ESC ]";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ckbGate
            // 
            this.ckbGate.AutoSize = true;
            this.ckbGate.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbGate.Location = new System.Drawing.Point(114, 28);
            this.ckbGate.Name = "ckbGate";
            this.ckbGate.Size = new System.Drawing.Size(103, 19);
            this.ckbGate.TabIndex = 17;
            this.ckbGate.Text = "Quản lý vào ra";
            this.ckbGate.UseVisualStyleBackColor = true;
            // 
            // btnSaveSystem
            // 
            this.btnSaveSystem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveSystem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveSystem.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveSystem.Location = new System.Drawing.Point(785, 21);
            this.btnSaveSystem.Name = "btnSaveSystem";
            this.btnSaveSystem.Size = new System.Drawing.Size(100, 30);
            this.btnSaveSystem.TabIndex = 13;
            this.btnSaveSystem.Text = "Lưu thông tin";
            this.btnSaveSystem.UseVisualStyleBackColor = true;
            this.btnSaveSystem.Click += new System.EventHandler(this.btnSaveSystem_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox2.Controls.Add(this.btnSaveDataInfo);
            this.groupBox2.Controls.Add(this.txtFindPathUrl);
            this.groupBox2.Controls.Add(this.txtPathUrl);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtDatabase);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtPwd);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtUid);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtServer);
            this.groupBox2.Controls.Add(this.label28);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(2, 82);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(986, 315);
            this.groupBox2.TabIndex = 34;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Cấu hình về dữ liệu";
            // 
            // btnSaveDataInfo
            // 
            this.btnSaveDataInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveDataInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveDataInfo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveDataInfo.Location = new System.Drawing.Point(824, 149);
            this.btnSaveDataInfo.Name = "btnSaveDataInfo";
            this.btnSaveDataInfo.Size = new System.Drawing.Size(145, 30);
            this.btnSaveDataInfo.TabIndex = 20;
            this.btnSaveDataInfo.Text = "Kiểm tra, lưu thông tin";
            this.btnSaveDataInfo.UseVisualStyleBackColor = true;
            this.btnSaveDataInfo.Click += new System.EventHandler(this.btnSaveDataInfo_Click);
            // 
            // txtFindPathUrl
            // 
            this.txtFindPathUrl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.txtFindPathUrl.Location = new System.Drawing.Point(835, 270);
            this.txtFindPathUrl.Name = "txtFindPathUrl";
            this.txtFindPathUrl.Size = new System.Drawing.Size(134, 30);
            this.txtFindPathUrl.TabIndex = 19;
            this.txtFindPathUrl.Text = "Chọn và lưu thông tin";
            this.txtFindPathUrl.UseVisualStyleBackColor = true;
            this.txtFindPathUrl.Click += new System.EventHandler(this.txtFindPathUrl_Click);
            // 
            // txtPathUrl
            // 
            this.txtPathUrl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPathUrl.Font = new System.Drawing.Font("Arial", 9F);
            this.txtPathUrl.Location = new System.Drawing.Point(18, 207);
            this.txtPathUrl.Multiline = true;
            this.txtPathUrl.Name = "txtPathUrl";
            this.txtPathUrl.Size = new System.Drawing.Size(951, 57);
            this.txtPathUrl.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 185);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(152, 15);
            this.label4.TabIndex = 17;
            this.label4.Text = "Thư mục lưu trữ ảnh cân:";
            // 
            // txtDatabase
            // 
            this.txtDatabase.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDatabase.Font = new System.Drawing.Font("Arial", 9F);
            this.txtDatabase.Location = new System.Drawing.Point(114, 113);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(855, 21);
            this.txtDatabase.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(43, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 15);
            this.label3.TabIndex = 15;
            this.label3.Text = "Tên CSDL:";
            // 
            // txtPwd
            // 
            this.txtPwd.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPwd.Font = new System.Drawing.Font("Arial", 9F);
            this.txtPwd.Location = new System.Drawing.Point(114, 86);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.Size = new System.Drawing.Size(855, 21);
            this.txtPwd.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(51, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 15);
            this.label2.TabIndex = 13;
            this.label2.Text = "Mật khẩu:";
            // 
            // txtUid
            // 
            this.txtUid.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUid.Font = new System.Drawing.Font("Arial", 9F);
            this.txtUid.Location = new System.Drawing.Point(114, 59);
            this.txtUid.Name = "txtUid";
            this.txtUid.Size = new System.Drawing.Size(855, 21);
            this.txtUid.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 15);
            this.label1.TabIndex = 11;
            this.label1.Text = "Tài khoản:";
            // 
            // txtServer
            // 
            this.txtServer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtServer.Font = new System.Drawing.Font("Arial", 9F);
            this.txtServer.Location = new System.Drawing.Point(114, 31);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(855, 21);
            this.txtServer.TabIndex = 10;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(20, 34);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(90, 15);
            this.label28.TabIndex = 9;
            this.label28.Text = "Máy chủ CSDL:";
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox3.Controls.Add(this.txtPassOnline);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.btnSaveAccOnlineInfor);
            this.groupBox3.Controls.Add(this.txtAccOnline);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(2, 631);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(986, 141);
            this.groupBox3.TabIndex = 35;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Cấu hình tài khoản đồng bộ sở";
            // 
            // txtPassOnline
            // 
            this.txtPassOnline.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPassOnline.Font = new System.Drawing.Font("Arial", 9F);
            this.txtPassOnline.Location = new System.Drawing.Point(114, 58);
            this.txtPassOnline.Name = "txtPassOnline";
            this.txtPassOnline.PasswordChar = '*';
            this.txtPassOnline.Size = new System.Drawing.Size(855, 21);
            this.txtPassOnline.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(51, 61);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 15);
            this.label5.TabIndex = 21;
            this.label5.Text = "Mật khẩu:";
            // 
            // btnSaveAccOnlineInfor
            // 
            this.btnSaveAccOnlineInfor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveAccOnlineInfor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveAccOnlineInfor.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveAccOnlineInfor.Location = new System.Drawing.Point(869, 95);
            this.btnSaveAccOnlineInfor.Name = "btnSaveAccOnlineInfor";
            this.btnSaveAccOnlineInfor.Size = new System.Drawing.Size(100, 30);
            this.btnSaveAccOnlineInfor.TabIndex = 12;
            this.btnSaveAccOnlineInfor.Text = "Lưu thông tin";
            this.btnSaveAccOnlineInfor.UseVisualStyleBackColor = true;
            this.btnSaveAccOnlineInfor.Click += new System.EventHandler(this.btnSaveAccOnlineInfor_Click);
            // 
            // txtAccOnline
            // 
            this.txtAccOnline.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAccOnline.Font = new System.Drawing.Font("Arial", 9F);
            this.txtAccOnline.Location = new System.Drawing.Point(114, 31);
            this.txtAccOnline.Name = "txtAccOnline";
            this.txtAccOnline.Size = new System.Drawing.Size(855, 21);
            this.txtAccOnline.TabIndex = 10;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(46, 34);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(64, 15);
            this.label9.TabIndex = 9;
            this.label9.Text = "Tài khoản:";
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox4.Controls.Add(this.btnSaveExelOnline);
            this.groupBox4.Controls.Add(this.txtLinkFileExcel);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(2, 403);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(986, 83);
            this.groupBox4.TabIndex = 36;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Cấu hình đồng bộ excel online";
            // 
            // btnSaveExelOnline
            // 
            this.btnSaveExelOnline.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveExelOnline.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveExelOnline.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveExelOnline.Location = new System.Drawing.Point(869, 26);
            this.btnSaveExelOnline.Name = "btnSaveExelOnline";
            this.btnSaveExelOnline.Size = new System.Drawing.Size(100, 30);
            this.btnSaveExelOnline.TabIndex = 12;
            this.btnSaveExelOnline.Text = "Lưu thông tin";
            this.btnSaveExelOnline.UseVisualStyleBackColor = true;
            this.btnSaveExelOnline.Click += new System.EventHandler(this.btnSaveExelOnline_Click);
            // 
            // txtLinkFileExcel
            // 
            this.txtLinkFileExcel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLinkFileExcel.Font = new System.Drawing.Font("Arial", 9F);
            this.txtLinkFileExcel.Location = new System.Drawing.Point(114, 31);
            this.txtLinkFileExcel.Name = "txtLinkFileExcel";
            this.txtLinkFileExcel.Size = new System.Drawing.Size(728, 21);
            this.txtLinkFileExcel.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(46, 34);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 15);
            this.label7.TabIndex = 9;
            this.label7.Text = "Link file:";
            // 
            // frmSystemsConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 778);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "frmSystemsConfig";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cấu hình hệ thống";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmSystemsConfig_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSystemsConfig_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSaveSystem;
        private System.Windows.Forms.CheckBox ckbMonitor;
        private System.Windows.Forms.CheckBox ckbScale;
        private System.Windows.Forms.CheckBox ckbGate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.TextBox txtPwd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPathUrl;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button txtFindPathUrl;
        private System.Windows.Forms.Button btnSaveDataInfo;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnSaveAccOnlineInfor;
        private System.Windows.Forms.TextBox txtAccOnline;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtPassOnline;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnSaveExelOnline;
        private System.Windows.Forms.TextBox txtLinkFileExcel;
        private System.Windows.Forms.Label label7;
    }
}