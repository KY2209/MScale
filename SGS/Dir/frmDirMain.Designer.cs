
namespace SGS
{
    partial class frmDirMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDirMain));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btnDirTools = new System.Windows.Forms.Button();
            this.btnDirInOutItem = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnDirVehicle = new System.Windows.Forms.Button();
            this.btnDirProduct = new System.Windows.Forms.Button();
            this.btnDirCustomer = new System.Windows.Forms.Button();
            this.btnMain = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.Indigo;
            this.splitContainer1.Panel1.Controls.Add(this.btnDirTools);
            this.splitContainer1.Panel1.Controls.Add(this.btnDirInOutItem);
            this.splitContainer1.Panel1.Controls.Add(this.btnExit);
            this.splitContainer1.Panel1.Controls.Add(this.btnDirVehicle);
            this.splitContainer1.Panel1.Controls.Add(this.btnDirProduct);
            this.splitContainer1.Panel1.Controls.Add(this.btnDirCustomer);
            this.splitContainer1.Panel1.Controls.Add(this.btnMain);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.splitContainer1_Panel2_ControlRemoved);
            this.splitContainer1.Size = new System.Drawing.Size(1000, 550);
            this.splitContainer1.SplitterDistance = 180;
            this.splitContainer1.TabIndex = 0;
            // 
            // btnDirTools
            // 
            this.btnDirTools.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDirTools.FlatAppearance.BorderSize = 0;
            this.btnDirTools.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDirTools.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDirTools.ForeColor = System.Drawing.Color.White;
            this.btnDirTools.Location = new System.Drawing.Point(0, 193);
            this.btnDirTools.Name = "btnDirTools";
            this.btnDirTools.Size = new System.Drawing.Size(180, 35);
            this.btnDirTools.TabIndex = 17;
            this.btnDirTools.Text = "Tiện ích, tùy chọn";
            this.btnDirTools.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDirTools.UseVisualStyleBackColor = true;
            this.btnDirTools.Click += new System.EventHandler(this.btnDirTools_Click);
            // 
            // btnDirInOutItem
            // 
            this.btnDirInOutItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDirInOutItem.FlatAppearance.BorderSize = 0;
            this.btnDirInOutItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDirInOutItem.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDirInOutItem.ForeColor = System.Drawing.Color.White;
            this.btnDirInOutItem.Location = new System.Drawing.Point(0, 157);
            this.btnDirInOutItem.Name = "btnDirInOutItem";
            this.btnDirInOutItem.Size = new System.Drawing.Size(180, 35);
            this.btnDirInOutItem.TabIndex = 16;
            this.btnDirInOutItem.Text = " Khoản thu, chi";
            this.btnDirInOutItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDirInOutItem.UseVisualStyleBackColor = true;
            this.btnDirInOutItem.Click += new System.EventHandler(this.btnDirInOutItem_Click);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Image = ((System.Drawing.Image)(resources.GetObject("btnExit.Image")));
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(0, 515);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(180, 35);
            this.btnExit.TabIndex = 15;
            this.btnExit.Text = "     Đóng";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Visible = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnDirVehicle
            // 
            this.btnDirVehicle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDirVehicle.FlatAppearance.BorderSize = 0;
            this.btnDirVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDirVehicle.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDirVehicle.ForeColor = System.Drawing.Color.White;
            this.btnDirVehicle.Location = new System.Drawing.Point(0, 121);
            this.btnDirVehicle.Name = "btnDirVehicle";
            this.btnDirVehicle.Size = new System.Drawing.Size(180, 35);
            this.btnDirVehicle.TabIndex = 14;
            this.btnDirVehicle.Text = " Phương tiện";
            this.btnDirVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDirVehicle.UseVisualStyleBackColor = true;
            this.btnDirVehicle.Click += new System.EventHandler(this.btnDirVehicle_Click);
            // 
            // btnDirProduct
            // 
            this.btnDirProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDirProduct.FlatAppearance.BorderSize = 0;
            this.btnDirProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDirProduct.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDirProduct.ForeColor = System.Drawing.Color.White;
            this.btnDirProduct.Location = new System.Drawing.Point(0, 85);
            this.btnDirProduct.Name = "btnDirProduct";
            this.btnDirProduct.Size = new System.Drawing.Size(180, 35);
            this.btnDirProduct.TabIndex = 13;
            this.btnDirProduct.Text = " Hàng hóa, dịch vụ";
            this.btnDirProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDirProduct.UseVisualStyleBackColor = true;
            this.btnDirProduct.Click += new System.EventHandler(this.btnDirProduct_Click);
            // 
            // btnDirCustomer
            // 
            this.btnDirCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDirCustomer.FlatAppearance.BorderSize = 0;
            this.btnDirCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDirCustomer.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDirCustomer.ForeColor = System.Drawing.Color.White;
            this.btnDirCustomer.Location = new System.Drawing.Point(0, 50);
            this.btnDirCustomer.Name = "btnDirCustomer";
            this.btnDirCustomer.Size = new System.Drawing.Size(180, 35);
            this.btnDirCustomer.TabIndex = 12;
            this.btnDirCustomer.Text = " Khách hàng, đối tác";
            this.btnDirCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDirCustomer.UseVisualStyleBackColor = true;
            this.btnDirCustomer.Click += new System.EventHandler(this.btnDirCustomer_Click);
            // 
            // btnMain
            // 
            this.btnMain.BackColor = System.Drawing.Color.Navy;
            this.btnMain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMain.FlatAppearance.BorderSize = 0;
            this.btnMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMain.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMain.ForeColor = System.Drawing.Color.White;
            this.btnMain.Location = new System.Drawing.Point(0, 0);
            this.btnMain.Name = "btnMain";
            this.btnMain.Size = new System.Drawing.Size(180, 50);
            this.btnMain.TabIndex = 11;
            this.btnMain.Text = "  +  Danh mục";
            this.btnMain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMain.UseVisualStyleBackColor = false;
            // 
            // frmDirMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.splitContainer1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "frmDirMain";
            this.ShowInTaskbar = false;
            this.Text = "Danh mục";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btnMain;
        private System.Windows.Forms.Button btnDirCustomer;
        private System.Windows.Forms.Button btnDirProduct;
        private System.Windows.Forms.Button btnDirVehicle;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDirInOutItem;
        private System.Windows.Forms.Button btnDirTools;
    }
}