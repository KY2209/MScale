
namespace SGS.Dir
{
    partial class frmDirTools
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
            this.ckbDirInOutItem = new System.Windows.Forms.CheckBox();
            this.ckbDirVehicle = new System.Windows.Forms.CheckBox();
            this.ckbDirProduct = new System.Windows.Forms.CheckBox();
            this.ckbDirCustomer = new System.Windows.Forms.CheckBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAction = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.ckbDirInOutItem);
            this.groupBox1.Controls.Add(this.ckbDirVehicle);
            this.groupBox1.Controls.Add(this.ckbDirProduct);
            this.groupBox1.Controls.Add(this.ckbDirCustomer);
            this.groupBox1.Location = new System.Drawing.Point(6, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(988, 150);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Đồng bộ dữ liệu Online -> Offline";
            // 
            // ckbDirInOutItem
            // 
            this.ckbDirInOutItem.AutoSize = true;
            this.ckbDirInOutItem.Checked = true;
            this.ckbDirInOutItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckbDirInOutItem.Location = new System.Drawing.Point(29, 112);
            this.ckbDirInOutItem.Name = "ckbDirInOutItem";
            this.ckbDirInOutItem.Size = new System.Drawing.Size(104, 19);
            this.ckbDirInOutItem.TabIndex = 3;
            this.ckbDirInOutItem.Text = "Khoản thu, chi";
            this.ckbDirInOutItem.UseVisualStyleBackColor = true;
            // 
            // ckbDirVehicle
            // 
            this.ckbDirVehicle.AutoSize = true;
            this.ckbDirVehicle.Checked = true;
            this.ckbDirVehicle.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckbDirVehicle.Location = new System.Drawing.Point(29, 84);
            this.ckbDirVehicle.Name = "ckbDirVehicle";
            this.ckbDirVehicle.Size = new System.Drawing.Size(94, 19);
            this.ckbDirVehicle.TabIndex = 2;
            this.ckbDirVehicle.Text = "Phương tiện";
            this.ckbDirVehicle.UseVisualStyleBackColor = true;
            // 
            // ckbDirProduct
            // 
            this.ckbDirProduct.AutoSize = true;
            this.ckbDirProduct.Checked = true;
            this.ckbDirProduct.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckbDirProduct.Location = new System.Drawing.Point(29, 56);
            this.ckbDirProduct.Name = "ckbDirProduct";
            this.ckbDirProduct.Size = new System.Drawing.Size(124, 19);
            this.ckbDirProduct.TabIndex = 1;
            this.ckbDirProduct.Text = "Hàng hóa, dịch vụ";
            this.ckbDirProduct.UseVisualStyleBackColor = true;
            // 
            // ckbDirCustomer
            // 
            this.ckbDirCustomer.AutoSize = true;
            this.ckbDirCustomer.Checked = true;
            this.ckbDirCustomer.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckbDirCustomer.Location = new System.Drawing.Point(29, 28);
            this.ckbDirCustomer.Name = "ckbDirCustomer";
            this.ckbDirCustomer.Size = new System.Drawing.Size(134, 19);
            this.ckbDirCustomer.TabIndex = 0;
            this.ckbDirCustomer.Text = "Khách hàng, đối tác";
            this.ckbDirCustomer.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(899, 514);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 30);
            this.btnClose.TabIndex = 25;
            this.btnClose.Text = "Đóng [ ESC ]";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAction
            // 
            this.btnAction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAction.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAction.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAction.Location = new System.Drawing.Point(6, 514);
            this.btnAction.Name = "btnAction";
            this.btnAction.Size = new System.Drawing.Size(105, 30);
            this.btnAction.TabIndex = 26;
            this.btnAction.Text = "Đồng bộ dữ liệu";
            this.btnAction.UseVisualStyleBackColor = true;
            // 
            // frmDirTools
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.btnAction);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "frmDirTools";
            this.ShowInTaskbar = false;
            this.Text = "Tiện ích";
            this.Load += new System.EventHandler(this.frmDirTools_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmDirTools_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAction;
        private System.Windows.Forms.CheckBox ckbDirInOutItem;
        private System.Windows.Forms.CheckBox ckbDirVehicle;
        private System.Windows.Forms.CheckBox ckbDirProduct;
        private System.Windows.Forms.CheckBox ckbDirCustomer;
    }
}