
namespace SGS.Scale
{
    partial class frmScaleInOutMoneyOffline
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmScaleInOutMoneyOffline));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbbTypeCate = new System.Windows.Forms.ComboBox();
            this.txtVehicleSearch = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnFindPartner = new System.Windows.Forms.Button();
            this.cbbTypeIdSearch = new System.Windows.Forms.ComboBox();
            this.lblTotalOut = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalIn = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblBg = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPrintBill = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dgvScaleInOutMoney = new System.Windows.Forms.DataGridView();
            this.btnDel = new System.Windows.Forms.Button();
            this.dgvScaleInOutMoneyId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyCustomerId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyCreateDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyTypeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyCategoryPaymentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyScaleId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyCustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyMoney = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyTypeCate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvScaleInOutMoneyCustomerAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScaleInOutMoney)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.cbbTypeCate);
            this.groupBox1.Controls.Add(this.txtVehicleSearch);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btnFindPartner);
            this.groupBox1.Controls.Add(this.cbbTypeIdSearch);
            this.groupBox1.Controls.Add(this.lblTotalOut);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lblTotalIn);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.lblBg);
            this.groupBox1.Controls.Add(this.dtpTo);
            this.groupBox1.Controls.Add(this.dtpFrom);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtKeyword);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(6, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(988, 80);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin tìm kiếm";
            // 
            // cbbTypeCate
            // 
            this.cbbTypeCate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbTypeCate.BackColor = System.Drawing.Color.White;
            this.cbbTypeCate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTypeCate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTypeCate.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.cbbTypeCate.FormattingEnabled = true;
            this.cbbTypeCate.Location = new System.Drawing.Point(531, 18);
            this.cbbTypeCate.Name = "cbbTypeCate";
            this.cbbTypeCate.Size = new System.Drawing.Size(149, 23);
            this.cbbTypeCate.TabIndex = 107;
            this.cbbTypeCate.SelectedIndexChanged += new System.EventHandler(this.cbbTypeCate_SelectedIndexChanged);
            // 
            // txtVehicleSearch
            // 
            this.txtVehicleSearch.Font = new System.Drawing.Font("Arial", 10F);
            this.txtVehicleSearch.Location = new System.Drawing.Point(92, 48);
            this.txtVehicleSearch.Name = "txtVehicleSearch";
            this.txtVehicleSearch.Size = new System.Drawing.Size(135, 23);
            this.txtVehicleSearch.TabIndex = 48;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F);
            this.label3.Location = new System.Drawing.Point(17, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 15);
            this.label3.TabIndex = 47;
            this.label3.Text = "NV, ghi chú:";
            // 
            // btnFindPartner
            // 
            this.btnFindPartner.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFindPartner.BackColor = System.Drawing.Color.White;
            this.btnFindPartner.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFindPartner.FlatAppearance.BorderSize = 0;
            this.btnFindPartner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindPartner.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindPartner.Image = ((System.Drawing.Image)(resources.GetObject("btnFindPartner.Image")));
            this.btnFindPartner.Location = new System.Drawing.Point(656, 52);
            this.btnFindPartner.Name = "btnFindPartner";
            this.btnFindPartner.Size = new System.Drawing.Size(20, 16);
            this.btnFindPartner.TabIndex = 46;
            this.btnFindPartner.UseVisualStyleBackColor = false;
            this.btnFindPartner.Click += new System.EventHandler(this.btnFindPartner_Click);
            // 
            // cbbTypeIdSearch
            // 
            this.cbbTypeIdSearch.BackColor = System.Drawing.Color.White;
            this.cbbTypeIdSearch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTypeIdSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTypeIdSearch.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbTypeIdSearch.FormattingEnabled = true;
            this.cbbTypeIdSearch.Items.AddRange(new object[] {
            "Tất cả khoản thu, chi",
            "Khoản thu",
            "Khoản chi"});
            this.cbbTypeIdSearch.Location = new System.Drawing.Point(375, 18);
            this.cbbTypeIdSearch.Name = "cbbTypeIdSearch";
            this.cbbTypeIdSearch.Size = new System.Drawing.Size(150, 23);
            this.cbbTypeIdSearch.TabIndex = 45;
            this.cbbTypeIdSearch.SelectedIndexChanged += new System.EventHandler(this.cbbTypeIdSearch_SelectedIndexChanged);
            // 
            // lblTotalOut
            // 
            this.lblTotalOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalOut.BackColor = System.Drawing.Color.White;
            this.lblTotalOut.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalOut.ForeColor = System.Drawing.Color.Red;
            this.lblTotalOut.Location = new System.Drawing.Point(821, 50);
            this.lblTotalOut.Name = "lblTotalOut";
            this.lblTotalOut.Size = new System.Drawing.Size(157, 18);
            this.lblTotalOut.TabIndex = 10;
            this.lblTotalOut.Text = "0";
            this.lblTotalOut.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(689, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 18);
            this.label2.TabIndex = 9;
            this.label2.Text = "Tổng chi:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalIn
            // 
            this.lblTotalIn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalIn.BackColor = System.Drawing.Color.White;
            this.lblTotalIn.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblTotalIn.Location = new System.Drawing.Point(821, 20);
            this.lblTotalIn.Name = "lblTotalIn";
            this.lblTotalIn.Size = new System.Drawing.Size(157, 18);
            this.lblTotalIn.TabIndex = 8;
            this.lblTotalIn.Text = "0";
            this.lblTotalIn.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label4.Location = new System.Drawing.Point(689, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(133, 18);
            this.label4.TabIndex = 7;
            this.label4.Text = "Tổng thu:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBg
            // 
            this.lblBg.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBg.BackColor = System.Drawing.Color.White;
            this.lblBg.Location = new System.Drawing.Point(686, 9);
            this.lblBg.Name = "lblBg";
            this.lblBg.Size = new System.Drawing.Size(300, 68);
            this.lblBg.TabIndex = 2;
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpTo.Font = new System.Drawing.Font("Arial", 9F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(233, 19);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(135, 21);
            this.dtpTo.TabIndex = 2;
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpFrom.Font = new System.Drawing.Font("Arial", 9F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(92, 19);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(135, 21);
            this.dtpFrom.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Image = ((System.Drawing.Image)(resources.GetObject("btnSearch.Image")));
            this.btnSearch.Location = new System.Drawing.Point(631, 51);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(20, 16);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 9F);
            this.label1.Location = new System.Drawing.Point(26, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Thời gian:";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKeyword.Font = new System.Drawing.Font("Arial", 10F);
            this.txtKeyword.Location = new System.Drawing.Point(233, 48);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(447, 23);
            this.txtKeyword.TabIndex = 3;
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrintReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintReport.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReport.Location = new System.Drawing.Point(265, 514);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(110, 30);
            this.btnPrintReport.TabIndex = 16;
            this.btnPrintReport.Text = "In báo cáo [ F9 ]";
            this.btnPrintReport.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(899, 514);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 30);
            this.btnClose.TabIndex = 17;
            this.btnClose.Text = "Đóng [ ESC ]";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPrintBill
            // 
            this.btnPrintBill.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrintBill.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintBill.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintBill.Location = new System.Drawing.Point(172, 514);
            this.btnPrintBill.Name = "btnPrintBill";
            this.btnPrintBill.Size = new System.Drawing.Size(90, 30);
            this.btnPrintBill.TabIndex = 15;
            this.btnPrintBill.Text = "In phiếu [ F8 ]";
            this.btnPrintBill.UseVisualStyleBackColor = true;
            this.btnPrintBill.Click += new System.EventHandler(this.btnPrintBill_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(6, 514);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 30);
            this.btnAdd.TabIndex = 18;
            this.btnAdd.Text = "Tạo phiếu";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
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
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvScaleInOutMoney.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvScaleInOutMoney.ColumnHeadersHeight = 26;
            this.dgvScaleInOutMoney.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvScaleInOutMoney.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvScaleInOutMoneyId,
            this.dgvScaleInOutMoneyCustomerId,
            this.dgvScaleInOutMoneyCreateDay,
            this.dgvScaleInOutMoneyTypeId,
            this.dgvScaleInOutMoneyCode,
            this.dgvScaleInOutMoneyCategoryPaymentName,
            this.dgvScaleInOutMoneyScaleId,
            this.dgvScaleInOutMoneyCustomerName,
            this.dgvScaleInOutMoneyMoney,
            this.dgvScaleInOutMoneyNote,
            this.dgvScaleInOutMoneyTypeCate,
            this.dgvScaleInOutMoneyCustomerAddress});
            this.dgvScaleInOutMoney.EnableHeadersVisualStyles = false;
            this.dgvScaleInOutMoney.Location = new System.Drawing.Point(6, 92);
            this.dgvScaleInOutMoney.MultiSelect = false;
            this.dgvScaleInOutMoney.Name = "dgvScaleInOutMoney";
            this.dgvScaleInOutMoney.ReadOnly = true;
            this.dgvScaleInOutMoney.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvScaleInOutMoney.RowHeadersWidth = 30;
            this.dgvScaleInOutMoney.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvScaleInOutMoney.RowTemplate.Height = 24;
            this.dgvScaleInOutMoney.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScaleInOutMoney.Size = new System.Drawing.Size(988, 416);
            this.dgvScaleInOutMoney.TabIndex = 27;
            this.dgvScaleInOutMoney.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvScaleInOutMoney_CellDoubleClick);
            this.dgvScaleInOutMoney.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvScaleInOutMoney_CellEnter);
            // 
            // btnDel
            // 
            this.btnDel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDel.Location = new System.Drawing.Point(89, 514);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(80, 30);
            this.btnDel.TabIndex = 28;
            this.btnDel.Text = "Xóa phiếu";
            this.btnDel.UseVisualStyleBackColor = true;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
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
            // dgvScaleInOutMoneyCreateDay
            // 
            this.dgvScaleInOutMoneyCreateDay.DataPropertyName = "CreateDay";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "dd/MM/yyyy HH:mm";
            this.dgvScaleInOutMoneyCreateDay.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvScaleInOutMoneyCreateDay.HeaderText = "Ngày, giờ tạo";
            this.dgvScaleInOutMoneyCreateDay.Name = "dgvScaleInOutMoneyCreateDay";
            this.dgvScaleInOutMoneyCreateDay.ReadOnly = true;
            this.dgvScaleInOutMoneyCreateDay.Width = 115;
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
            // dgvScaleInOutMoneyCode
            // 
            this.dgvScaleInOutMoneyCode.DataPropertyName = "Code";
            this.dgvScaleInOutMoneyCode.HeaderText = "Số phiếu";
            this.dgvScaleInOutMoneyCode.Name = "dgvScaleInOutMoneyCode";
            this.dgvScaleInOutMoneyCode.ReadOnly = true;
            this.dgvScaleInOutMoneyCode.Width = 70;
            // 
            // dgvScaleInOutMoneyCategoryPaymentName
            // 
            this.dgvScaleInOutMoneyCategoryPaymentName.DataPropertyName = "categoryPaymentName";
            this.dgvScaleInOutMoneyCategoryPaymentName.HeaderText = "Khoản thu, chi";
            this.dgvScaleInOutMoneyCategoryPaymentName.Name = "dgvScaleInOutMoneyCategoryPaymentName";
            this.dgvScaleInOutMoneyCategoryPaymentName.ReadOnly = true;
            this.dgvScaleInOutMoneyCategoryPaymentName.Width = 225;
            // 
            // dgvScaleInOutMoneyScaleId
            // 
            this.dgvScaleInOutMoneyScaleId.DataPropertyName = "ScaleId";
            dataGridViewCellStyle3.NullValue = " ";
            this.dgvScaleInOutMoneyScaleId.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvScaleInOutMoneyScaleId.HeaderText = "Phiếu cân";
            this.dgvScaleInOutMoneyScaleId.Name = "dgvScaleInOutMoneyScaleId";
            this.dgvScaleInOutMoneyScaleId.ReadOnly = true;
            this.dgvScaleInOutMoneyScaleId.Width = 80;
            // 
            // dgvScaleInOutMoneyCustomerName
            // 
            this.dgvScaleInOutMoneyCustomerName.DataPropertyName = "customerName";
            this.dgvScaleInOutMoneyCustomerName.HeaderText = "Khách hàng";
            this.dgvScaleInOutMoneyCustomerName.Name = "dgvScaleInOutMoneyCustomerName";
            this.dgvScaleInOutMoneyCustomerName.ReadOnly = true;
            this.dgvScaleInOutMoneyCustomerName.Width = 280;
            // 
            // dgvScaleInOutMoneyMoney
            // 
            this.dgvScaleInOutMoneyMoney.DataPropertyName = "Money";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            dataGridViewCellStyle4.NullValue = null;
            this.dgvScaleInOutMoneyMoney.DefaultCellStyle = dataGridViewCellStyle4;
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
            // dgvScaleInOutMoneyCustomerAddress
            // 
            this.dgvScaleInOutMoneyCustomerAddress.DataPropertyName = "CustomerAddress";
            this.dgvScaleInOutMoneyCustomerAddress.HeaderText = "Address";
            this.dgvScaleInOutMoneyCustomerAddress.MinimumWidth = 2;
            this.dgvScaleInOutMoneyCustomerAddress.Name = "dgvScaleInOutMoneyCustomerAddress";
            this.dgvScaleInOutMoneyCustomerAddress.ReadOnly = true;
            this.dgvScaleInOutMoneyCustomerAddress.Visible = false;
            this.dgvScaleInOutMoneyCustomerAddress.Width = 2;
            // 
            // frmScaleInOutMoneyOffline
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.btnDel);
            this.Controls.Add(this.dgvScaleInOutMoney);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnPrintReport);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnPrintBill);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "frmScaleInOutMoneyOffline";
            this.ShowInTaskbar = false;
            this.Text = "frmScaleInOutMoneyOffline";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmScaleInOutMoneyOffline_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmScaleInOutMoneyOffline_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScaleInOutMoney)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnFindPartner;
        private System.Windows.Forms.ComboBox cbbTypeIdSearch;
        private System.Windows.Forms.Label lblTotalOut;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTotalIn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblBg;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.TextBox txtVehicleSearch;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnPrintBill;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgvScaleInOutMoney;
        public System.Windows.Forms.ComboBox cbbTypeCate;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyCustomerId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyCreateDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyTypeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyCategoryPaymentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyScaleId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyMoney;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyTypeCate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvScaleInOutMoneyCustomerAddress;
    }
}