
namespace SGS.Gate
{
    partial class frmGateHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGateHistory));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblTotalItems = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblBg = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.btnSearchVehicle = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEnter = new System.Windows.Forms.Button();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPrintBill = new System.Windows.Forms.Button();
            this.dgvBill = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBillVehicleCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBillProductWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBillTimeIn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBillTimeOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBillTransportationCompany = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBillCompanyId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBillCreatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBillModifiedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBillNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnStartCamTvt = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btbNext = new System.Windows.Forms.Button();
            this.lblCamMsg = new System.Windows.Forms.Label();
            this.btnTriggerBSX = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBill)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.lblTotalItems);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lblBg);
            this.groupBox1.Controls.Add(this.dtpTo);
            this.groupBox1.Controls.Add(this.dtpFrom);
            this.groupBox1.Controls.Add(this.btnSearchVehicle);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnEnter);
            this.groupBox1.Controls.Add(this.txtKeyword);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(4, 338);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1189, 64);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin tìm kiếm";
            // 
            // lblTotalItems
            // 
            this.lblTotalItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalItems.BackColor = System.Drawing.Color.White;
            this.lblTotalItems.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalItems.Location = new System.Drawing.Point(1069, 26);
            this.lblTotalItems.Name = "lblTotalItems";
            this.lblTotalItems.Size = new System.Drawing.Size(110, 18);
            this.lblTotalItems.TabIndex = 6;
            this.lblTotalItems.Text = "0";
            this.lblTotalItems.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(945, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 18);
            this.label2.TabIndex = 4;
            this.label2.Text = "Số lượt vào, ra:";
            // 
            // lblBg
            // 
            this.lblBg.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBg.BackColor = System.Drawing.Color.White;
            this.lblBg.Location = new System.Drawing.Point(930, 9);
            this.lblBg.Name = "lblBg";
            this.lblBg.Size = new System.Drawing.Size(257, 52);
            this.lblBg.TabIndex = 2;
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpTo.Font = new System.Drawing.Font("Arial", 9F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(233, 25);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(135, 21);
            this.dtpTo.TabIndex = 2;
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpFrom.Font = new System.Drawing.Font("Arial", 9F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(92, 25);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(135, 21);
            this.dtpFrom.TabIndex = 1;
            // 
            // btnSearchVehicle
            // 
            this.btnSearchVehicle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchVehicle.BackColor = System.Drawing.Color.White;
            this.btnSearchVehicle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchVehicle.FlatAppearance.BorderSize = 0;
            this.btnSearchVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchVehicle.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchVehicle.Image = ((System.Drawing.Image)(resources.GetObject("btnSearchVehicle.Image")));
            this.btnSearchVehicle.Location = new System.Drawing.Point(880, 27);
            this.btnSearchVehicle.Name = "btnSearchVehicle";
            this.btnSearchVehicle.Size = new System.Drawing.Size(20, 16);
            this.btnSearchVehicle.TabIndex = 4;
            this.btnSearchVehicle.UseVisualStyleBackColor = false;
            this.btnSearchVehicle.Click += new System.EventHandler(this.btnSearchVehicle_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 9F);
            this.label1.Location = new System.Drawing.Point(26, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Thời gian:";
            // 
            // btnEnter
            // 
            this.btnEnter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnter.BackColor = System.Drawing.Color.White;
            this.btnEnter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnter.FlatAppearance.BorderSize = 0;
            this.btnEnter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnter.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnter.Image = ((System.Drawing.Image)(resources.GetObject("btnEnter.Image")));
            this.btnEnter.Location = new System.Drawing.Point(902, 26);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(18, 18);
            this.btnEnter.TabIndex = 5;
            this.btnEnter.UseVisualStyleBackColor = false;
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);
            // 
            // txtKeyword
            // 
            this.txtKeyword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKeyword.Font = new System.Drawing.Font("Arial", 9F);
            this.txtKeyword.Location = new System.Drawing.Point(374, 25);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(550, 21);
            this.txtKeyword.TabIndex = 3;
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKeyword_KeyDown);
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrintReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintReport.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReport.Location = new System.Drawing.Point(153, 525);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(110, 30);
            this.btnPrintReport.TabIndex = 8;
            this.btnPrintReport.Text = "In báo cáo [ F9 ]";
            this.btnPrintReport.UseVisualStyleBackColor = true;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(1098, 525);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 30);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Đóng [ ESC ]";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPrintBill
            // 
            this.btnPrintBill.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrintBill.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintBill.Enabled = false;
            this.btnPrintBill.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintBill.Location = new System.Drawing.Point(4, 525);
            this.btnPrintBill.Name = "btnPrintBill";
            this.btnPrintBill.Size = new System.Drawing.Size(146, 30);
            this.btnPrintBill.TabIndex = 7;
            this.btnPrintBill.Text = "In phiếu vào, ra [ F5 ]";
            this.btnPrintBill.UseVisualStyleBackColor = true;
            this.btnPrintBill.Click += new System.EventHandler(this.btnPrintBill_Click);
            // 
            // dgvBill
            // 
            this.dgvBill.AllowUserToAddRows = false;
            this.dgvBill.AllowUserToDeleteRows = false;
            this.dgvBill.AllowUserToResizeColumns = false;
            this.dgvBill.AllowUserToResizeRows = false;
            this.dgvBill.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBill.BackgroundColor = System.Drawing.Color.White;
            this.dgvBill.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvBill.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBill.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.dgvBill.ColumnHeadersHeight = 26;
            this.dgvBill.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBill.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.dgvBillVehicleCode,
            this.dgvBillProductWeight,
            this.dgvBillTimeIn,
            this.dgvBillTimeOut,
            this.dgvBillTransportationCompany,
            this.dgvBillCompanyId,
            this.dgvBillCreatedOn,
            this.dgvBillModifiedOn,
            this.dgvBillNote});
            this.dgvBill.EnableHeadersVisualStyles = false;
            this.dgvBill.Location = new System.Drawing.Point(4, 410);
            this.dgvBill.MultiSelect = false;
            this.dgvBill.Name = "dgvBill";
            this.dgvBill.ReadOnly = true;
            this.dgvBill.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvBill.RowHeadersVisible = false;
            this.dgvBill.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvBill.RowTemplate.Height = 24;
            this.dgvBill.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBill.Size = new System.Drawing.Size(1189, 109);
            this.dgvBill.TabIndex = 6;
            this.dgvBill.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBill_CellDoubleClick);
            this.dgvBill.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBill_CellEnter);
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "id";
            this.Column1.HeaderText = "id";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Visible = false;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "rfidCode";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Visible = false;
            // 
            // dgvBillVehicleCode
            // 
            this.dgvBillVehicleCode.DataPropertyName = "vehicleCode";
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvBillVehicleCode.DefaultCellStyle = dataGridViewCellStyle17;
            this.dgvBillVehicleCode.HeaderText = "  Biển số xe";
            this.dgvBillVehicleCode.Name = "dgvBillVehicleCode";
            this.dgvBillVehicleCode.ReadOnly = true;
            this.dgvBillVehicleCode.Width = 90;
            // 
            // dgvBillProductWeight
            // 
            this.dgvBillProductWeight.DataPropertyName = "productWeight";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle18.Format = "N2";
            dataGridViewCellStyle18.NullValue = null;
            this.dgvBillProductWeight.DefaultCellStyle = dataGridViewCellStyle18;
            this.dgvBillProductWeight.HeaderText = "Trọng lượng";
            this.dgvBillProductWeight.Name = "dgvBillProductWeight";
            this.dgvBillProductWeight.ReadOnly = true;
            this.dgvBillProductWeight.Visible = false;
            this.dgvBillProductWeight.Width = 90;
            // 
            // dgvBillTimeIn
            // 
            this.dgvBillTimeIn.DataPropertyName = "timeIn";
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle19.Format = "dd/MM/yyyy HH:mm";
            this.dgvBillTimeIn.DefaultCellStyle = dataGridViewCellStyle19;
            this.dgvBillTimeIn.HeaderText = "    Giờ vào cổng";
            this.dgvBillTimeIn.Name = "dgvBillTimeIn";
            this.dgvBillTimeIn.ReadOnly = true;
            this.dgvBillTimeIn.Width = 138;
            // 
            // dgvBillTimeOut
            // 
            this.dgvBillTimeOut.DataPropertyName = "timeOut";
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle20.Format = "dd/MM/yyyy HH:mm";
            this.dgvBillTimeOut.DefaultCellStyle = dataGridViewCellStyle20;
            this.dgvBillTimeOut.HeaderText = "    Giờ ra cổng";
            this.dgvBillTimeOut.Name = "dgvBillTimeOut";
            this.dgvBillTimeOut.ReadOnly = true;
            this.dgvBillTimeOut.Width = 140;
            // 
            // dgvBillTransportationCompany
            // 
            this.dgvBillTransportationCompany.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvBillTransportationCompany.DataPropertyName = "transportationCompany";
            this.dgvBillTransportationCompany.HeaderText = "Khách hàng, đối tác";
            this.dgvBillTransportationCompany.Name = "dgvBillTransportationCompany";
            this.dgvBillTransportationCompany.ReadOnly = true;
            // 
            // dgvBillCompanyId
            // 
            this.dgvBillCompanyId.DataPropertyName = "companyId";
            this.dgvBillCompanyId.HeaderText = "companyId";
            this.dgvBillCompanyId.Name = "dgvBillCompanyId";
            this.dgvBillCompanyId.ReadOnly = true;
            this.dgvBillCompanyId.Visible = false;
            // 
            // dgvBillCreatedOn
            // 
            this.dgvBillCreatedOn.DataPropertyName = "createdOn";
            this.dgvBillCreatedOn.HeaderText = "createdOn";
            this.dgvBillCreatedOn.Name = "dgvBillCreatedOn";
            this.dgvBillCreatedOn.ReadOnly = true;
            this.dgvBillCreatedOn.Visible = false;
            // 
            // dgvBillModifiedOn
            // 
            this.dgvBillModifiedOn.DataPropertyName = "modifiedOn";
            this.dgvBillModifiedOn.HeaderText = "modifiedOn";
            this.dgvBillModifiedOn.Name = "dgvBillModifiedOn";
            this.dgvBillModifiedOn.ReadOnly = true;
            this.dgvBillModifiedOn.Visible = false;
            // 
            // dgvBillNote
            // 
            this.dgvBillNote.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvBillNote.DataPropertyName = "note";
            this.dgvBillNote.HeaderText = "Ghi chú";
            this.dgvBillNote.Name = "dgvBillNote";
            this.dgvBillNote.ReadOnly = true;
            this.dgvBillNote.Width = 257;
            // 
            // btnStartCamTvt
            // 
            this.btnStartCamTvt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartCamTvt.Location = new System.Drawing.Point(12, 256);
            this.btnStartCamTvt.Name = "btnStartCamTvt";
            this.btnStartCamTvt.Size = new System.Drawing.Size(138, 30);
            this.btnStartCamTvt.TabIndex = 11;
            this.btnStartCamTvt.Text = "Kết nối Camera";
            this.btnStartCamTvt.UseVisualStyleBackColor = true;
            this.btnStartCamTvt.Click += new System.EventHandler(this.btnStartCamTvt_Click);
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 15;
            this.listBox1.Location = new System.Drawing.Point(402, 259);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(780, 60);
            this.listBox1.TabIndex = 15;
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(156, 259);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(237, 30);
            this.lblStatus.TabIndex = 16;
            this.lblStatus.Text = "status";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.Location = new System.Drawing.Point(58, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(362, 245);
            this.panel1.TabIndex = 17;
            // 
            // panel4
            // 
            this.panel4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel4.Controls.Add(this.label5);
            this.panel4.Location = new System.Drawing.Point(780, 1);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(362, 245);
            this.panel4.TabIndex = 19;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.SystemColors.GrayText;
            this.label5.Location = new System.Drawing.Point(5, 6);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(350, 232);
            this.label5.TabIndex = 21;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(5, 249);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(1187, 80);
            this.label3.TabIndex = 20;
            // 
            // panel2
            // 
            this.panel2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(419, 1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(362, 245);
            this.panel2.TabIndex = 21;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.GrayText;
            this.label4.Location = new System.Drawing.Point(5, 6);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(350, 232);
            this.label4.TabIndex = 21;
            // 
            // btnPrev
            // 
            this.btnPrev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrev.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrev.Location = new System.Drawing.Point(4, 6);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(30, 233);
            this.btnPrev.TabIndex = 22;
            this.btnPrev.Text = "<";
            this.btnPrev.UseVisualStyleBackColor = true;
            // 
            // btbNext
            // 
            this.btbNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btbNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btbNext.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbNext.Location = new System.Drawing.Point(1162, 6);
            this.btbNext.Name = "btbNext";
            this.btbNext.Size = new System.Drawing.Size(30, 233);
            this.btbNext.TabIndex = 23;
            this.btbNext.Text = ">";
            this.btbNext.UseVisualStyleBackColor = true;
            // 
            // lblCamMsg
            // 
            this.lblCamMsg.BackColor = System.Drawing.Color.White;
            this.lblCamMsg.ForeColor = System.Drawing.Color.Red;
            this.lblCamMsg.Location = new System.Drawing.Point(159, 293);
            this.lblCamMsg.Name = "lblCamMsg";
            this.lblCamMsg.Size = new System.Drawing.Size(234, 28);
            this.lblCamMsg.TabIndex = 24;
            this.lblCamMsg.Text = "lbStatusCamera";
            this.lblCamMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnTriggerBSX
            // 
            this.btnTriggerBSX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTriggerBSX.Location = new System.Drawing.Point(12, 292);
            this.btnTriggerBSX.Name = "btnTriggerBSX";
            this.btnTriggerBSX.Size = new System.Drawing.Size(138, 30);
            this.btnTriggerBSX.TabIndex = 25;
            this.btnTriggerBSX.Text = "Nhận diện biển số";
            this.btnTriggerBSX.UseVisualStyleBackColor = true;
            this.btnTriggerBSX.Click += new System.EventHandler(this.btnTriggerBSX_Click);
            // 
            // frmGateHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 560);
            this.Controls.Add(this.btnTriggerBSX);
            this.Controls.Add(this.lblCamMsg);
            this.Controls.Add(this.btbNext);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnStartCamTvt);
            this.Controls.Add(this.btnPrintReport);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnPrintBill);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvBill);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "frmGateHistory";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lịch sử vào, ra";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmGateHistory_Load);
            this.Shown += new System.EventHandler(this.frmGateHistory_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmGateHistory_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBill)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblTotalItems;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblBg;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Button btnSearchVehicle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnPrintBill;
        private System.Windows.Forms.DataGridView dgvBill;
        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.Button btnStartCamTvt;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btbNext;
        private System.Windows.Forms.Label lblCamMsg;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBillVehicleCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBillProductWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBillTimeIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBillTimeOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBillTransportationCompany;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBillCompanyId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBillCreatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBillModifiedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBillNote;
        private System.Windows.Forms.Button btnTriggerBSX;
    }
}