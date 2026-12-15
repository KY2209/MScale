
namespace SGS.Scale
{
    partial class frmScaleDebtInfoOffline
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblTotalInOut = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblDebtDirect = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblMoneyDebt = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblCustomerAddress = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvScaleInOutMoney = new System.Windows.Forms.DataGridView();
            this.dgvScaleInOutMoneyId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyCustomerId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyTypeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyCategoryPaymentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyScaleId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyCustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyMoney = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyTypeCate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScaleInOutMoney)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblTotalInOut);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.lblDebtDirect);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.lblMoneyDebt);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.lblCustomerAddress);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lblCustomerName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(6, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(972, 110);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin chung";
            // 
            // lblTotalInOut
            // 
            this.lblTotalInOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalInOut.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTotalInOut.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalInOut.Location = new System.Drawing.Point(795, 47);
            this.lblTotalInOut.Name = "lblTotalInOut";
            this.lblTotalInOut.Size = new System.Drawing.Size(169, 24);
            this.lblTotalInOut.TabIndex = 9;
            this.lblTotalInOut.Text = "-/-";
            this.lblTotalInOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label7.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(665, 47);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(126, 24);
            this.label7.TabIndex = 8;
            this.label7.Text = "Tổng tiền thu - chi";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDebtDirect
            // 
            this.lblDebtDirect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDebtDirect.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblDebtDirect.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDebtDirect.Location = new System.Drawing.Point(795, 17);
            this.lblDebtDirect.Name = "lblDebtDirect";
            this.lblDebtDirect.Size = new System.Drawing.Size(169, 24);
            this.lblDebtDirect.TabIndex = 7;
            this.lblDebtDirect.Text = "-/-";
            this.lblDebtDirect.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(665, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(126, 24);
            this.label4.TabIndex = 6;
            this.label4.Text = "Tổng tiền nợ";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMoneyDebt
            // 
            this.lblMoneyDebt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMoneyDebt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMoneyDebt.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoneyDebt.Location = new System.Drawing.Point(795, 77);
            this.lblMoneyDebt.Name = "lblMoneyDebt";
            this.lblMoneyDebt.Size = new System.Drawing.Size(169, 24);
            this.lblMoneyDebt.TabIndex = 5;
            this.lblMoneyDebt.Text = "-/-";
            this.lblMoneyDebt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(665, 77);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 24);
            this.label5.TabIndex = 4;
            this.label5.Text = "Công nợ";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCustomerAddress
            // 
            this.lblCustomerAddress.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerAddress.Location = new System.Drawing.Point(110, 47);
            this.lblCustomerAddress.Name = "lblCustomerAddress";
            this.lblCustomerAddress.Size = new System.Drawing.Size(463, 24);
            this.lblCustomerAddress.TabIndex = 3;
            this.lblCustomerAddress.Text = "-/-";
            this.lblCustomerAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(56, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Địa chỉ:";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerName.Location = new System.Drawing.Point(110, 17);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(463, 24);
            this.lblCustomerName.TabIndex = 1;
            this.lblCustomerName.Text = "-/-";
            this.lblCustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Khách hàng:";
            // 
            // dgvScaleInOutMoney
            // 
            this.dgvScaleInOutMoney.AllowUserToAddRows = false;
            this.dgvScaleInOutMoney.AllowUserToDeleteRows = false;
            this.dgvScaleInOutMoney.AllowUserToResizeColumns = false;
            this.dgvScaleInOutMoney.AllowUserToResizeRows = false;
            this.dgvScaleInOutMoney.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvScaleInOutMoney.BackgroundColor = System.Drawing.Color.White;
            this.dgvScaleInOutMoney.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvScaleInOutMoney.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvScaleInOutMoney.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this.dgvScaleInOutMoney.ColumnHeadersHeight = 26;
            this.dgvScaleInOutMoney.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvScaleInOutMoney.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvScaleInOutMoneyId,
            this.dgvScaleInOutMoneyCustomerId,
            this.dgvScaleInOutMoneyTypeId,
            this.dgvScaleInOutMoneyCategoryPaymentName,
            this.dgvScaleInOutMoneyCode,
            this.dgvScaleInOutMoneyScaleId,
            this.Column3,
            this.dgvScaleInOutMoneyCustomerName,
            this.dgvScaleInOutMoneyMoney,
            this.dgvScaleInOutMoneyNote,
            this.dgvScaleInOutMoneyTypeCate});
            this.dgvScaleInOutMoney.EnableHeadersVisualStyles = false;
            this.dgvScaleInOutMoney.Location = new System.Drawing.Point(6, 122);
            this.dgvScaleInOutMoney.MultiSelect = false;
            this.dgvScaleInOutMoney.Name = "dgvScaleInOutMoney";
            this.dgvScaleInOutMoney.ReadOnly = true;
            this.dgvScaleInOutMoney.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvScaleInOutMoney.RowHeadersWidth = 30;
            this.dgvScaleInOutMoney.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvScaleInOutMoney.RowTemplate.Height = 24;
            this.dgvScaleInOutMoney.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScaleInOutMoney.Size = new System.Drawing.Size(972, 397);
            this.dgvScaleInOutMoney.TabIndex = 28;
            // 
            // dgvScaleInOutMoneyId
            // 
            this.dgvScaleInOutMoneyId.DataPropertyName = "id";
            this.dgvScaleInOutMoneyId.HeaderText = "id";
            this.dgvScaleInOutMoneyId.Name = "dgvScaleInOutMoneyId";
            this.dgvScaleInOutMoneyId.ReadOnly = true;
            this.dgvScaleInOutMoneyId.Visible = false;
            // 
            // dgvScaleInOutMoneyCustomerId
            // 
            this.dgvScaleInOutMoneyCustomerId.DataPropertyName = "customerId";
            this.dgvScaleInOutMoneyCustomerId.HeaderText = "customerId";
            this.dgvScaleInOutMoneyCustomerId.Name = "dgvScaleInOutMoneyCustomerId";
            this.dgvScaleInOutMoneyCustomerId.ReadOnly = true;
            this.dgvScaleInOutMoneyCustomerId.Visible = false;
            // 
            // dgvScaleInOutMoneyTypeId
            // 
            this.dgvScaleInOutMoneyTypeId.DataPropertyName = "typeId";
            this.dgvScaleInOutMoneyTypeId.HeaderText = "Thể loại";
            this.dgvScaleInOutMoneyTypeId.Name = "dgvScaleInOutMoneyTypeId";
            this.dgvScaleInOutMoneyTypeId.ReadOnly = true;
            this.dgvScaleInOutMoneyTypeId.Visible = false;
            this.dgvScaleInOutMoneyTypeId.Width = 62;
            // 
            // dgvScaleInOutMoneyCategoryPaymentName
            // 
            this.dgvScaleInOutMoneyCategoryPaymentName.DataPropertyName = "categoryPaymentName";
            this.dgvScaleInOutMoneyCategoryPaymentName.HeaderText = "Khoản thu, chi";
            this.dgvScaleInOutMoneyCategoryPaymentName.Name = "dgvScaleInOutMoneyCategoryPaymentName";
            this.dgvScaleInOutMoneyCategoryPaymentName.ReadOnly = true;
            this.dgvScaleInOutMoneyCategoryPaymentName.Width = 200;
            // 
            // dgvScaleInOutMoneyCode
            // 
            this.dgvScaleInOutMoneyCode.DataPropertyName = "Code";
            this.dgvScaleInOutMoneyCode.HeaderText = "Số phiếu";
            this.dgvScaleInOutMoneyCode.Name = "dgvScaleInOutMoneyCode";
            this.dgvScaleInOutMoneyCode.ReadOnly = true;
            this.dgvScaleInOutMoneyCode.Width = 140;
            // 
            // dgvScaleInOutMoneyScaleId
            // 
            this.dgvScaleInOutMoneyScaleId.DataPropertyName = "ScaleId";
            dataGridViewCellStyle18.NullValue = null;
            this.dgvScaleInOutMoneyScaleId.DefaultCellStyle = dataGridViewCellStyle18;
            this.dgvScaleInOutMoneyScaleId.HeaderText = "Phiếu cân";
            this.dgvScaleInOutMoneyScaleId.Name = "dgvScaleInOutMoneyScaleId";
            this.dgvScaleInOutMoneyScaleId.ReadOnly = true;
            this.dgvScaleInOutMoneyScaleId.Width = 80;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "CreatedOn";
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle19.Format = "dd/MM/yyyy HH:mm";
            this.Column3.DefaultCellStyle = dataGridViewCellStyle19;
            this.Column3.HeaderText = "Ngày, giờ tạo";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 115;
            // 
            // dgvScaleInOutMoneyCustomerName
            // 
            this.dgvScaleInOutMoneyCustomerName.DataPropertyName = "customerName";
            this.dgvScaleInOutMoneyCustomerName.HeaderText = "Khách hàng";
            this.dgvScaleInOutMoneyCustomerName.Name = "dgvScaleInOutMoneyCustomerName";
            this.dgvScaleInOutMoneyCustomerName.ReadOnly = true;
            this.dgvScaleInOutMoneyCustomerName.Visible = false;
            this.dgvScaleInOutMoneyCustomerName.Width = 280;
            // 
            // dgvScaleInOutMoneyMoney
            // 
            this.dgvScaleInOutMoneyMoney.DataPropertyName = "Money";
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle20.Format = "N0";
            dataGridViewCellStyle20.NullValue = null;
            this.dgvScaleInOutMoneyMoney.DefaultCellStyle = dataGridViewCellStyle20;
            this.dgvScaleInOutMoneyMoney.HeaderText = "Tổng tiền";
            this.dgvScaleInOutMoneyMoney.Name = "dgvScaleInOutMoneyMoney";
            this.dgvScaleInOutMoneyMoney.ReadOnly = true;
            // 
            // dgvScaleInOutMoneyNote
            // 
            this.dgvScaleInOutMoneyNote.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvScaleInOutMoneyNote.DataPropertyName = "Note";
            this.dgvScaleInOutMoneyNote.HeaderText = "Ghi chú";
            this.dgvScaleInOutMoneyNote.Name = "dgvScaleInOutMoneyNote";
            this.dgvScaleInOutMoneyNote.ReadOnly = true;
            // 
            // dgvScaleInOutMoneyTypeCate
            // 
            this.dgvScaleInOutMoneyTypeCate.DataPropertyName = "typeCate";
            this.dgvScaleInOutMoneyTypeCate.HeaderText = "typeCate";
            this.dgvScaleInOutMoneyTypeCate.Name = "dgvScaleInOutMoneyTypeCate";
            this.dgvScaleInOutMoneyTypeCate.ReadOnly = true;
            this.dgvScaleInOutMoneyTypeCate.Visible = false;
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrintReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintReport.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReport.Location = new System.Drawing.Point(6, 525);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(110, 30);
            this.btnPrintReport.TabIndex = 29;
            this.btnPrintReport.Text = "In báo cáo [ F9 ]";
            this.btnPrintReport.UseVisualStyleBackColor = true;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(883, 525);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 30);
            this.btnClose.TabIndex = 30;
            this.btnClose.Text = "Đóng [ ESC ]";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmScaleDebtInfoOffline
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnPrintReport);
            this.Controls.Add(this.dgvScaleInOutMoney);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.KeyPreview = true;
            this.MaximumSize = new System.Drawing.Size(1000, 600);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "frmScaleDebtInfoOffline";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tổng hợp công nợ khách hàng";
            this.Load += new System.EventHandler(this.frmScaleDebtInfoOffline_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmScaleDebtInfoOffline_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScaleInOutMoney)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblMoneyDebt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label lblCustomerName;
        public System.Windows.Forms.Label lblCustomerAddress;
        private System.Windows.Forms.DataGridView dgvScaleInOutMoney;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyCustomerId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyTypeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyCategoryPaymentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyScaleId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyMoney;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyTypeCate;
        private System.Windows.Forms.Label lblTotalInOut;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblDebtDirect;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Button btnClose;
    }
}