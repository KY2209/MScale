
namespace SGS.Scale
{
    partial class frmScaleListConfig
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
            this.ckbScaleTimeIn = new System.Windows.Forms.CheckBox();
            this.ckbScaleWeightIn = new System.Windows.Forms.CheckBox();
            this.ckbScaleTimeOut = new System.Windows.Forms.CheckBox();
            this.ckbScaleWeightOut = new System.Windows.Forms.CheckBox();
            this.ckbScaleTotalMoney = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.ckbScaleWeightImpurity = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // ckbScaleTimeIn
            // 
            this.ckbScaleTimeIn.AutoSize = true;
            this.ckbScaleTimeIn.Location = new System.Drawing.Point(27, 26);
            this.ckbScaleTimeIn.Name = "ckbScaleTimeIn";
            this.ckbScaleTimeIn.Size = new System.Drawing.Size(131, 19);
            this.ckbScaleTimeIn.TabIndex = 0;
            this.ckbScaleTimeIn.Text = "Thời gian cân lần 1";
            this.ckbScaleTimeIn.UseVisualStyleBackColor = true;
            // 
            // ckbScaleWeightIn
            // 
            this.ckbScaleWeightIn.AutoSize = true;
            this.ckbScaleWeightIn.Location = new System.Drawing.Point(27, 62);
            this.ckbScaleWeightIn.Name = "ckbScaleWeightIn";
            this.ckbScaleWeightIn.Size = new System.Drawing.Size(140, 19);
            this.ckbScaleWeightIn.TabIndex = 1;
            this.ckbScaleWeightIn.Text = "Khối lượng cân lần 1";
            this.ckbScaleWeightIn.UseVisualStyleBackColor = true;
            // 
            // ckbScaleTimeOut
            // 
            this.ckbScaleTimeOut.AutoSize = true;
            this.ckbScaleTimeOut.Location = new System.Drawing.Point(27, 98);
            this.ckbScaleTimeOut.Name = "ckbScaleTimeOut";
            this.ckbScaleTimeOut.Size = new System.Drawing.Size(131, 19);
            this.ckbScaleTimeOut.TabIndex = 2;
            this.ckbScaleTimeOut.Text = "Thời gian cân lần 2";
            this.ckbScaleTimeOut.UseVisualStyleBackColor = true;
            // 
            // ckbScaleWeightOut
            // 
            this.ckbScaleWeightOut.AutoSize = true;
            this.ckbScaleWeightOut.Location = new System.Drawing.Point(27, 134);
            this.ckbScaleWeightOut.Name = "ckbScaleWeightOut";
            this.ckbScaleWeightOut.Size = new System.Drawing.Size(140, 19);
            this.ckbScaleWeightOut.TabIndex = 3;
            this.ckbScaleWeightOut.Text = "Khối lượng cân lần 2";
            this.ckbScaleWeightOut.UseVisualStyleBackColor = true;
            // 
            // ckbScaleTotalMoney
            // 
            this.ckbScaleTotalMoney.AutoSize = true;
            this.ckbScaleTotalMoney.Location = new System.Drawing.Point(27, 206);
            this.ckbScaleTotalMoney.Name = "ckbScaleTotalMoney";
            this.ckbScaleTotalMoney.Size = new System.Drawing.Size(77, 19);
            this.ckbScaleTotalMoney.TabIndex = 4;
            this.ckbScaleTotalMoney.Text = "Tổng tiền";
            this.ckbScaleTotalMoney.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(51, 253);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 18;
            this.btnSave.Text = "Lưu thông tin";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(147, 253);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 30);
            this.btnClose.TabIndex = 19;
            this.btnClose.Text = "Đóng [ESC]";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ckbScaleWeightImpurity
            // 
            this.ckbScaleWeightImpurity.AutoSize = true;
            this.ckbScaleWeightImpurity.Location = new System.Drawing.Point(27, 170);
            this.ckbScaleWeightImpurity.Name = "ckbScaleWeightImpurity";
            this.ckbScaleWeightImpurity.Size = new System.Drawing.Size(133, 19);
            this.ckbScaleWeightImpurity.TabIndex = 20;
            this.ckbScaleWeightImpurity.Text = "Khối lượng tạp chất";
            this.ckbScaleWeightImpurity.UseVisualStyleBackColor = true;
            // 
            // frmScaleListConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 311);
            this.Controls.Add(this.ckbScaleWeightImpurity);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.ckbScaleTotalMoney);
            this.Controls.Add(this.ckbScaleWeightOut);
            this.Controls.Add(this.ckbScaleTimeOut);
            this.Controls.Add(this.ckbScaleWeightIn);
            this.Controls.Add(this.ckbScaleTimeIn);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.KeyPreview = true;
            this.MaximumSize = new System.Drawing.Size(300, 350);
            this.MinimumSize = new System.Drawing.Size(300, 350);
            this.Name = "frmScaleListConfig";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cấu hình danh sách phiếu cân";
            this.Load += new System.EventHandler(this.frmScaleListConfig_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmScaleListConfig_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox ckbScaleTimeIn;
        private System.Windows.Forms.CheckBox ckbScaleWeightIn;
        private System.Windows.Forms.CheckBox ckbScaleTimeOut;
        private System.Windows.Forms.CheckBox ckbScaleWeightOut;
        private System.Windows.Forms.CheckBox ckbScaleTotalMoney;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.CheckBox ckbScaleWeightImpurity;
    }
}