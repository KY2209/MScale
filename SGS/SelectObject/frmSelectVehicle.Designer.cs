
namespace SGS.Scale
{
    partial class frmSelectVehicle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSelectVehicle));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSearchPartner = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.dgvVehicle = new System.Windows.Forms.DataGridView();
            this.dgvVehicleId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvVehicleVehiceCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvVehicleRfidCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvVehicleDriverName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvVehicleDriverPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvVehicleTonnageDefault = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCustomerCompanyId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grbInfo = new System.Windows.Forms.GroupBox();
            this.txtTransportationCompany = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDriverPhone = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtTonnageDefault = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRfidCode = new System.Windows.Forms.TextBox();
            this.txtVehiceCode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicle)).BeginInit();
            this.grbInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.btnSearchPartner);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtKeyword);
            this.groupBox1.Location = new System.Drawing.Point(7, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(768, 64);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin tìm kiếm";
            // 
            // btnSearchPartner
            // 
            this.btnSearchPartner.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchPartner.BackColor = System.Drawing.Color.White;
            this.btnSearchPartner.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchPartner.FlatAppearance.BorderSize = 0;
            this.btnSearchPartner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchPartner.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchPartner.Image = ((System.Drawing.Image)(resources.GetObject("btnSearchPartner.Image")));
            this.btnSearchPartner.Location = new System.Drawing.Point(727, 26);
            this.btnSearchPartner.Name = "btnSearchPartner";
            this.btnSearchPartner.Size = new System.Drawing.Size(20, 16);
            this.btnSearchPartner.TabIndex = 26;
            this.btnSearchPartner.UseVisualStyleBackColor = false;
            this.btnSearchPartner.Click += new System.EventHandler(this.btnSearchPartner_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Từ khóa tìm kiếm:";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(118, 24);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(630, 21);
            this.txtKeyword.TabIndex = 0;
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKeyword_KeyDown);
            // 
            // dgvVehicle
            // 
            this.dgvVehicle.AllowUserToAddRows = false;
            this.dgvVehicle.AllowUserToDeleteRows = false;
            this.dgvVehicle.AllowUserToResizeColumns = false;
            this.dgvVehicle.AllowUserToResizeRows = false;
            this.dgvVehicle.BackgroundColor = System.Drawing.Color.White;
            this.dgvVehicle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvVehicle.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvVehicle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dgvVehicle.ColumnHeadersHeight = 26;
            this.dgvVehicle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvVehicle.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvVehicleId,
            this.dgvVehicleVehiceCode,
            this.dgvVehicleRfidCode,
            this.dgvVehicleDriverName,
            this.dgvVehicleDriverPhone,
            this.dgvVehicleTonnageDefault,
            this.dgvCustomerCompanyId});
            this.dgvVehicle.EnableHeadersVisualStyles = false;
            this.dgvVehicle.Location = new System.Drawing.Point(7, 75);
            this.dgvVehicle.MultiSelect = false;
            this.dgvVehicle.Name = "dgvVehicle";
            this.dgvVehicle.ReadOnly = true;
            this.dgvVehicle.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvVehicle.RowHeadersWidth = 30;
            this.dgvVehicle.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvVehicle.RowTemplate.Height = 24;
            this.dgvVehicle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVehicle.Size = new System.Drawing.Size(768, 221);
            this.dgvVehicle.TabIndex = 1;
            this.dgvVehicle.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomer_CellDoubleClick);
            // 
            // dgvVehicleId
            // 
            this.dgvVehicleId.DataPropertyName = "id";
            this.dgvVehicleId.HeaderText = "dgvVehicleId";
            this.dgvVehicleId.Name = "dgvVehicleId";
            this.dgvVehicleId.ReadOnly = true;
            this.dgvVehicleId.Visible = false;
            // 
            // dgvVehicleVehiceCode
            // 
            this.dgvVehicleVehiceCode.DataPropertyName = "vehiceCode";
            this.dgvVehicleVehiceCode.HeaderText = "Biển số";
            this.dgvVehicleVehiceCode.Name = "dgvVehicleVehiceCode";
            this.dgvVehicleVehiceCode.ReadOnly = true;
            // 
            // dgvVehicleRfidCode
            // 
            this.dgvVehicleRfidCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvVehicleRfidCode.DataPropertyName = "rfidCode";
            this.dgvVehicleRfidCode.HeaderText = "Thẻ RFID";
            this.dgvVehicleRfidCode.Name = "dgvVehicleRfidCode";
            this.dgvVehicleRfidCode.ReadOnly = true;
            // 
            // dgvVehicleDriverName
            // 
            this.dgvVehicleDriverName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvVehicleDriverName.DataPropertyName = "driverName";
            this.dgvVehicleDriverName.HeaderText = "Lái xe";
            this.dgvVehicleDriverName.Name = "dgvVehicleDriverName";
            this.dgvVehicleDriverName.ReadOnly = true;
            // 
            // dgvVehicleDriverPhone
            // 
            this.dgvVehicleDriverPhone.DataPropertyName = "driverPhone";
            this.dgvVehicleDriverPhone.HeaderText = "Điện thoại lái xe";
            this.dgvVehicleDriverPhone.Name = "dgvVehicleDriverPhone";
            this.dgvVehicleDriverPhone.ReadOnly = true;
            this.dgvVehicleDriverPhone.Width = 130;
            // 
            // dgvVehicleTonnageDefault
            // 
            this.dgvVehicleTonnageDefault.DataPropertyName = "tonnageDefault";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle14.Format = "N1";
            dataGridViewCellStyle14.NullValue = null;
            this.dgvVehicleTonnageDefault.DefaultCellStyle = dataGridViewCellStyle14;
            this.dgvVehicleTonnageDefault.HeaderText = "Trọng tải (tấn)";
            this.dgvVehicleTonnageDefault.Name = "dgvVehicleTonnageDefault";
            this.dgvVehicleTonnageDefault.ReadOnly = true;
            this.dgvVehicleTonnageDefault.Width = 90;
            // 
            // dgvCustomerCompanyId
            // 
            this.dgvCustomerCompanyId.DataPropertyName = "companyId";
            this.dgvCustomerCompanyId.HeaderText = "Column10";
            this.dgvCustomerCompanyId.Name = "dgvCustomerCompanyId";
            this.dgvCustomerCompanyId.ReadOnly = true;
            this.dgvCustomerCompanyId.Visible = false;
            // 
            // grbInfo
            // 
            this.grbInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbInfo.Controls.Add(this.txtTransportationCompany);
            this.grbInfo.Controls.Add(this.label5);
            this.grbInfo.Controls.Add(this.txtDriverPhone);
            this.grbInfo.Controls.Add(this.label9);
            this.grbInfo.Controls.Add(this.txtDriverName);
            this.grbInfo.Controls.Add(this.label8);
            this.grbInfo.Controls.Add(this.txtTonnageDefault);
            this.grbInfo.Controls.Add(this.label4);
            this.grbInfo.Controls.Add(this.label3);
            this.grbInfo.Controls.Add(this.txtRfidCode);
            this.grbInfo.Controls.Add(this.txtVehiceCode);
            this.grbInfo.Controls.Add(this.label2);
            this.grbInfo.Enabled = false;
            this.grbInfo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbInfo.Location = new System.Drawing.Point(7, 302);
            this.grbInfo.Name = "grbInfo";
            this.grbInfo.Size = new System.Drawing.Size(768, 115);
            this.grbInfo.TabIndex = 5;
            this.grbInfo.TabStop = false;
            this.grbInfo.Text = "Thông tin";
            // 
            // txtTransportationCompany
            // 
            this.txtTransportationCompany.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTransportationCompany.BackColor = System.Drawing.Color.White;
            this.txtTransportationCompany.Font = new System.Drawing.Font("Arial", 9F);
            this.txtTransportationCompany.Location = new System.Drawing.Point(370, 74);
            this.txtTransportationCompany.Name = "txtTransportationCompany";
            this.txtTransportationCompany.Size = new System.Drawing.Size(379, 21);
            this.txtTransportationCompany.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 9F);
            this.label5.Location = new System.Drawing.Point(290, 77);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 15);
            this.label5.TabIndex = 19;
            this.label5.Text = "Chủ sở hữu:";
            // 
            // txtDriverPhone
            // 
            this.txtDriverPhone.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDriverPhone.BackColor = System.Drawing.Color.White;
            this.txtDriverPhone.Font = new System.Drawing.Font("Arial", 9F);
            this.txtDriverPhone.Location = new System.Drawing.Point(370, 47);
            this.txtDriverPhone.Name = "txtDriverPhone";
            this.txtDriverPhone.Size = new System.Drawing.Size(379, 21);
            this.txtDriverPhone.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 9F);
            this.label9.Location = new System.Drawing.Point(284, 50);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 15);
            this.label9.TabIndex = 17;
            this.label9.Text = "Số điện thoại:";
            // 
            // txtDriverName
            // 
            this.txtDriverName.BackColor = System.Drawing.Color.White;
            this.txtDriverName.Font = new System.Drawing.Font("Arial", 9F);
            this.txtDriverName.Location = new System.Drawing.Point(91, 47);
            this.txtDriverName.Name = "txtDriverName";
            this.txtDriverName.Size = new System.Drawing.Size(181, 21);
            this.txtDriverName.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 9F);
            this.label8.Location = new System.Drawing.Point(304, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 15);
            this.label8.TabIndex = 15;
            this.label8.Text = "Thẻ RFID:";
            // 
            // txtTonnageDefault
            // 
            this.txtTonnageDefault.BackColor = System.Drawing.Color.White;
            this.txtTonnageDefault.Font = new System.Drawing.Font("Arial", 9F);
            this.txtTonnageDefault.Location = new System.Drawing.Point(91, 74);
            this.txtTonnageDefault.Name = "txtTonnageDefault";
            this.txtTonnageDefault.Size = new System.Drawing.Size(181, 21);
            this.txtTonnageDefault.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 9F);
            this.label4.Location = new System.Drawing.Point(29, 77);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 15);
            this.label4.TabIndex = 5;
            this.label4.Text = "Tải trọng:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F);
            this.label3.Location = new System.Drawing.Point(45, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Lái xe:";
            // 
            // txtRfidCode
            // 
            this.txtRfidCode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRfidCode.BackColor = System.Drawing.Color.White;
            this.txtRfidCode.Font = new System.Drawing.Font("Arial", 9F);
            this.txtRfidCode.Location = new System.Drawing.Point(370, 20);
            this.txtRfidCode.Name = "txtRfidCode";
            this.txtRfidCode.Size = new System.Drawing.Size(379, 21);
            this.txtRfidCode.TabIndex = 6;
            // 
            // txtVehiceCode
            // 
            this.txtVehiceCode.BackColor = System.Drawing.Color.White;
            this.txtVehiceCode.Font = new System.Drawing.Font("Arial", 9F);
            this.txtVehiceCode.Location = new System.Drawing.Point(91, 20);
            this.txtVehiceCode.Name = "txtVehiceCode";
            this.txtVehiceCode.Size = new System.Drawing.Size(181, 21);
            this.txtVehiceCode.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9F);
            this.label2.Location = new System.Drawing.Point(35, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "Biển số:";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Enabled = false;
            this.btnCancel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(371, 424);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 25;
            this.btnCancel.Text = "Bỏ qua";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnDel
            // 
            this.btnDel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDel.Enabled = false;
            this.btnDel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDel.Location = new System.Drawing.Point(280, 424);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(90, 30);
            this.btnDel.TabIndex = 24;
            this.btnDel.Text = "Xóa";
            this.btnDel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Enabled = false;
            this.btnSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(189, 424);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 23;
            this.btnSave.Text = "Ghi nhận";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(7, 424);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 30);
            this.btnAdd.TabIndex = 21;
            this.btnAdd.Text = "Thêm mới";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.Enabled = false;
            this.btnEdit.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.Location = new System.Drawing.Point(98, 424);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(90, 30);
            this.btnEdit.TabIndex = 22;
            this.btnEdit.Text = "Cập nhật";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(680, 424);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 30);
            this.btnClose.TabIndex = 26;
            this.btnClose.Text = "Đóng [ ESC ]";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmSelectVehicle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnDel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.grbInfo);
            this.Controls.Add(this.dgvVehicle);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.KeyPreview = true;
            this.Name = "frmSelectVehicle";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chọn phương tiện";
            this.Load += new System.EventHandler(this.frmSelectVehicle_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSelectVehicle_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicle)).EndInit();
            this.grbInfo.ResumeLayout(false);
            this.grbInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnSearchPartner;
        private System.Windows.Forms.DataGridView dgvVehicle;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvVehicleId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvVehicleVehiceCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvVehicleRfidCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvVehicleDriverName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvVehicleDriverPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvVehicleTonnageDefault;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCustomerCompanyId;
        private System.Windows.Forms.GroupBox grbInfo;
        private System.Windows.Forms.TextBox txtTransportationCompany;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDriverPhone;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtDriverName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtTonnageDefault;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRfidCode;
        private System.Windows.Forms.TextBox txtVehiceCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnClose;
    }
}