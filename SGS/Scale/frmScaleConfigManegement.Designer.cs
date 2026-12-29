
namespace SGS.Scale
{
    partial class frmScaleConfigManegement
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
            this.ckbRecommend = new System.Windows.Forms.CheckBox();
            this.cbkImpurity = new System.Windows.Forms.CheckBox();
            this.ckbScaleOneTimes = new System.Windows.Forms.CheckBox();
            this.cbbType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.ckbAutoScale = new System.Windows.Forms.CheckBox();
            this.ckbUserScaleChange = new System.Windows.Forms.CheckBox();
            this.cbkUserDebtAndPayment = new System.Windows.Forms.CheckBox();
            this.btnSaveManagerment1 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ckbSendNotifiWhenChangeConfig = new System.Windows.Forms.CheckBox();
            this.ckbSendNotifiWhenScaleComplete = new System.Windows.Forms.CheckBox();
            this.btnSaveToMobileApp = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.ckbPrintNoControl = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.nudNumCopies = new System.Windows.Forms.NumericUpDown();
            this.ckbPrintNotView = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbScaleBillType = new System.Windows.Forms.ComboBox();
            this.btnSaveBill = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumCopies)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.ckbRecommend);
            this.groupBox1.Controls.Add(this.cbkImpurity);
            this.groupBox1.Controls.Add(this.ckbScaleOneTimes);
            this.groupBox1.Controls.Add(this.cbbType);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.ckbAutoScale);
            this.groupBox1.Controls.Add(this.ckbUserScaleChange);
            this.groupBox1.Controls.Add(this.cbkUserDebtAndPayment);
            this.groupBox1.Controls.Add(this.btnSaveManagerment1);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(2, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(992, 111);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cấu hình chế độ cân/ thanh toán/ công nợ";
            // 
            // ckbRecommend
            // 
            this.ckbRecommend.AutoSize = true;
            this.ckbRecommend.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbRecommend.Location = new System.Drawing.Point(630, 75);
            this.ckbRecommend.Name = "ckbRecommend";
            this.ckbRecommend.Size = new System.Drawing.Size(280, 19);
            this.ckbRecommend.TabIndex = 21;
            this.ckbRecommend.Text = "Gợi ý thông tin khách hàng khi chọn lại biển số";
            this.ckbRecommend.UseVisualStyleBackColor = true;
            // 
            // cbkImpurity
            // 
            this.cbkImpurity.AutoSize = true;
            this.cbkImpurity.Font = new System.Drawing.Font("Arial", 9F);
            this.cbkImpurity.Location = new System.Drawing.Point(481, 23);
            this.cbkImpurity.Name = "cbkImpurity";
            this.cbkImpurity.Size = new System.Drawing.Size(88, 19);
            this.cbkImpurity.TabIndex = 20;
            this.cbkImpurity.Text = "Có tạp chất";
            this.cbkImpurity.UseVisualStyleBackColor = true;
            this.cbkImpurity.Visible = false;
            // 
            // ckbScaleOneTimes
            // 
            this.ckbScaleOneTimes.AutoSize = true;
            this.ckbScaleOneTimes.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbScaleOneTimes.Location = new System.Drawing.Point(630, 49);
            this.ckbScaleOneTimes.Name = "ckbScaleOneTimes";
            this.ckbScaleOneTimes.Size = new System.Drawing.Size(260, 19);
            this.ckbScaleOneTimes.TabIndex = 19;
            this.ckbScaleOneTimes.Text = "Cân hàng 1 lần với khối lượng xe mặc định";
            this.ckbScaleOneTimes.UseVisualStyleBackColor = true;
            // 
            // cbbType
            // 
            this.cbbType.BackColor = System.Drawing.Color.White;
            this.cbbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbType.Font = new System.Drawing.Font("Arial", 10F);
            this.cbbType.FormattingEnabled = true;
            this.cbbType.Items.AddRange(new object[] {
            "Nhập hàng",
            "Xuất hàng",
            "Dịch vụ",
            "Trung chuyển",
            "Khác"});
            this.cbbType.Location = new System.Drawing.Point(195, 53);
            this.cbbType.Name = "cbbType";
            this.cbbType.Size = new System.Drawing.Size(211, 24);
            this.cbbType.TabIndex = 18;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(50, 57);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 15);
            this.label3.TabIndex = 17;
            this.label3.Text = "Hình thức cân ưu tiên:";
            // 
            // ckbAutoScale
            // 
            this.ckbAutoScale.AutoSize = true;
            this.ckbAutoScale.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbAutoScale.Location = new System.Drawing.Point(50, 23);
            this.ckbAutoScale.Name = "ckbAutoScale";
            this.ckbAutoScale.Size = new System.Drawing.Size(152, 19);
            this.ckbAutoScale.TabIndex = 16;
            this.ckbAutoScale.Text = "Bật chế độ cân tự động";
            this.ckbAutoScale.UseVisualStyleBackColor = true;
            // 
            // ckbUserScaleChange
            // 
            this.ckbUserScaleChange.AutoSize = true;
            this.ckbUserScaleChange.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbUserScaleChange.Location = new System.Drawing.Point(270, 23);
            this.ckbUserScaleChange.Name = "ckbUserScaleChange";
            this.ckbUserScaleChange.Size = new System.Drawing.Size(168, 19);
            this.ckbUserScaleChange.TabIndex = 15;
            this.ckbUserScaleChange.Text = "Cấu hình khối lượng cân?";
            this.ckbUserScaleChange.UseVisualStyleBackColor = true;
            // 
            // cbkUserDebtAndPayment
            // 
            this.cbkUserDebtAndPayment.AutoSize = true;
            this.cbkUserDebtAndPayment.Font = new System.Drawing.Font("Arial", 9F);
            this.cbkUserDebtAndPayment.Location = new System.Drawing.Point(630, 23);
            this.cbkUserDebtAndPayment.Name = "cbkUserDebtAndPayment";
            this.cbkUserDebtAndPayment.Size = new System.Drawing.Size(239, 19);
            this.cbkUserDebtAndPayment.TabIndex = 14;
            this.cbkUserDebtAndPayment.Text = "Sử dụng tính năng thanh toán/ công nợ";
            this.cbkUserDebtAndPayment.UseVisualStyleBackColor = true;
            // 
            // btnSaveManagerment1
            // 
            this.btnSaveManagerment1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveManagerment1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveManagerment1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveManagerment1.Location = new System.Drawing.Point(881, 17);
            this.btnSaveManagerment1.Name = "btnSaveManagerment1";
            this.btnSaveManagerment1.Size = new System.Drawing.Size(100, 30);
            this.btnSaveManagerment1.TabIndex = 13;
            this.btnSaveManagerment1.Text = "Lưu thông tin";
            this.btnSaveManagerment1.UseVisualStyleBackColor = true;
            this.btnSaveManagerment1.Click += new System.EventHandler(this.btnSaveManagerment1_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.ckbSendNotifiWhenChangeConfig);
            this.groupBox2.Controls.Add(this.ckbSendNotifiWhenScaleComplete);
            this.groupBox2.Controls.Add(this.btnSaveToMobileApp);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(2, 121);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(992, 60);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Cấu hình thiết bị di động";
            // 
            // ckbSendNotifiWhenChangeConfig
            // 
            this.ckbSendNotifiWhenChangeConfig.AutoSize = true;
            this.ckbSendNotifiWhenChangeConfig.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbSendNotifiWhenChangeConfig.Location = new System.Drawing.Point(50, 24);
            this.ckbSendNotifiWhenChangeConfig.Name = "ckbSendNotifiWhenChangeConfig";
            this.ckbSendNotifiWhenChangeConfig.Size = new System.Drawing.Size(218, 19);
            this.ckbSendNotifiWhenChangeConfig.TabIndex = 16;
            this.ckbSendNotifiWhenChangeConfig.Text = "Gửi thông báo khi thay đổi cấu hình";
            this.ckbSendNotifiWhenChangeConfig.UseVisualStyleBackColor = true;
            // 
            // ckbSendNotifiWhenScaleComplete
            // 
            this.ckbSendNotifiWhenScaleComplete.AutoSize = true;
            this.ckbSendNotifiWhenScaleComplete.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbSendNotifiWhenScaleComplete.Location = new System.Drawing.Point(332, 24);
            this.ckbSendNotifiWhenScaleComplete.Name = "ckbSendNotifiWhenScaleComplete";
            this.ckbSendNotifiWhenScaleComplete.Size = new System.Drawing.Size(211, 19);
            this.ckbSendNotifiWhenScaleComplete.TabIndex = 14;
            this.ckbSendNotifiWhenScaleComplete.Text = "Gửi thông báo khi cân hoàn thành";
            this.ckbSendNotifiWhenScaleComplete.UseVisualStyleBackColor = true;
            // 
            // btnSaveToMobileApp
            // 
            this.btnSaveToMobileApp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveToMobileApp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveToMobileApp.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveToMobileApp.Location = new System.Drawing.Point(881, 17);
            this.btnSaveToMobileApp.Name = "btnSaveToMobileApp";
            this.btnSaveToMobileApp.Size = new System.Drawing.Size(100, 30);
            this.btnSaveToMobileApp.TabIndex = 13;
            this.btnSaveToMobileApp.Text = "Lưu thông tin";
            this.btnSaveToMobileApp.UseVisualStyleBackColor = true;
            this.btnSaveToMobileApp.Click += new System.EventHandler(this.btnSaveToMobileApp_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.ckbPrintNoControl);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.nudNumCopies);
            this.groupBox3.Controls.Add(this.ckbPrintNotView);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.cbbScaleBillType);
            this.groupBox3.Controls.Add(this.btnSaveBill);
            this.groupBox3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(2, 187);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(992, 60);
            this.groupBox3.TabIndex = 18;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Cấu hình in phiếu/ báo cáo";
            // 
            // ckbPrintNoControl
            // 
            this.ckbPrintNoControl.AutoSize = true;
            this.ckbPrintNoControl.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbPrintNoControl.Location = new System.Drawing.Point(444, 24);
            this.ckbPrintNoControl.Name = "ckbPrintNoControl";
            this.ckbPrintNoControl.Size = new System.Drawing.Size(101, 19);
            this.ckbPrintNoControl.TabIndex = 19;
            this.ckbPrintNoControl.Text = "In phiếu tự do";
            this.ckbPrintNoControl.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.ckbPrintNoControl.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(329, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 15);
            this.label2.TabIndex = 18;
            this.label2.Text = "Số bản in:";
            // 
            // nudNumCopies
            // 
            this.nudNumCopies.Font = new System.Drawing.Font("Arial", 9F);
            this.nudNumCopies.Location = new System.Drawing.Point(394, 23);
            this.nudNumCopies.Name = "nudNumCopies";
            this.nudNumCopies.Size = new System.Drawing.Size(44, 21);
            this.nudNumCopies.TabIndex = 15;
            this.nudNumCopies.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudNumCopies.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // ckbPrintNotView
            // 
            this.ckbPrintNotView.AutoSize = true;
            this.ckbPrintNotView.Font = new System.Drawing.Font("Arial", 9F);
            this.ckbPrintNotView.Location = new System.Drawing.Point(630, 24);
            this.ckbPrintNotView.Name = "ckbPrintNotView";
            this.ckbPrintNotView.Size = new System.Drawing.Size(188, 19);
            this.ckbPrintNotView.TabIndex = 16;
            this.ckbPrintNotView.Text = "In phiếu cân không xem trước";
            this.ckbPrintNotView.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(10, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 15);
            this.label1.TabIndex = 15;
            this.label1.Text = "Mẫu phiếu cân:";
            // 
            // cbbScaleBillType
            // 
            this.cbbScaleBillType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbScaleBillType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbScaleBillType.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbScaleBillType.FormattingEnabled = true;
            this.cbbScaleBillType.Items.AddRange(new object[] {
            "Mẫu phiếu A5 - Ngang",
            "Mẫu phiếu A5 - Dọc",
            "Mẫu phiếu A4 - Có hình",
            "Mẫu phiếu A4 - Không hình",
            "Mẫu phiếu A5 - Dịch vụ - Ngang",
            "Mẫu phiếu A5 - Dịch vụ - Dọc",
            "Mẫu phiếu A4 - 06 ảnh",
            "Mẫu phiếu A4 - Có hình - M3",
            "Mẫu phiếu A5 - M3",
            "Mẫu phiếu A5 - 2Lien",
            "Mẫu phiếu A5 - Ngang - 2 Ảnh",
            "Mẫu phiếu A4 - 6 hình - M3",
            "Mẫu phiếu A4 - Không hình M2"});
            this.cbbScaleBillType.Location = new System.Drawing.Point(104, 22);
            this.cbbScaleBillType.Name = "cbbScaleBillType";
            this.cbbScaleBillType.Size = new System.Drawing.Size(200, 23);
            this.cbbScaleBillType.TabIndex = 14;
            // 
            // btnSaveBill
            // 
            this.btnSaveBill.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveBill.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveBill.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveBill.Location = new System.Drawing.Point(881, 17);
            this.btnSaveBill.Name = "btnSaveBill";
            this.btnSaveBill.Size = new System.Drawing.Size(100, 30);
            this.btnSaveBill.TabIndex = 17;
            this.btnSaveBill.Text = "Lưu thông tin";
            this.btnSaveBill.UseVisualStyleBackColor = true;
            this.btnSaveBill.Click += new System.EventHandler(this.btnSaveBill_Click);
            // 
            // frmScaleConfigManegement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "frmScaleConfigManegement";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cấu hình quản lý";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmScaleConfigManegement_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmScaleConfigManegement_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumCopies)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSaveManagerment1;
        private System.Windows.Forms.CheckBox cbkUserDebtAndPayment;
        private System.Windows.Forms.CheckBox ckbUserScaleChange;
        private System.Windows.Forms.CheckBox ckbAutoScale;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox ckbSendNotifiWhenChangeConfig;
        private System.Windows.Forms.CheckBox ckbSendNotifiWhenScaleComplete;
        private System.Windows.Forms.Button btnSaveToMobileApp;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnSaveBill;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbbScaleBillType;
        private System.Windows.Forms.CheckBox ckbPrintNotView;
        private System.Windows.Forms.NumericUpDown nudNumCopies;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox ckbPrintNoControl;
        private System.Windows.Forms.CheckBox ckbScaleOneTimes;
        private System.Windows.Forms.CheckBox cbkImpurity;
        private System.Windows.Forms.CheckBox ckbRecommend;
    }
}