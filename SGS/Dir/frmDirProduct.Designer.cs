
namespace SGS.Dir
{
    partial class frmDirProduct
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDirProduct));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.grbInfo = new System.Windows.Forms.GroupBox();
            this.cbbMineral = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btnGetLicensePlate = new System.Windows.Forms.Button();
            this.txtUnitName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cbbUnit = new System.Windows.Forms.ComboBox();
            this.txtTypeProduct = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtProportion = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPriceOutput = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPriceInput = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSearchProduct = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvProduct = new System.Windows.Forms.DataGridView();
            this.dgvProductId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvProductCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvProductUnitId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvProductUnitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvProducProportion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvProducPriceInput = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvProductPriceOutput = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvProducTypeProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvProducCompanyId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmMineralCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grbInfo.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduct)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Enabled = false;
            this.btnSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(188, 512);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Ghi nhận";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Enabled = false;
            this.btnCancel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(348, 512);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(65, 30);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Bỏ qua";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnDel
            // 
            this.btnDel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDel.Location = new System.Drawing.Point(279, 512);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(68, 30);
            this.btnDel.TabIndex = 14;
            this.btnDel.Text = "Xóa";
            this.btnDel.UseVisualStyleBackColor = true;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(899, 512);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 30);
            this.btnClose.TabIndex = 18;
            this.btnClose.Text = "Đóng [ ESC ]";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(6, 512);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 30);
            this.btnAdd.TabIndex = 12;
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
            this.btnEdit.Location = new System.Drawing.Point(97, 512);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(90, 30);
            this.btnEdit.TabIndex = 13;
            this.btnEdit.Text = "Cập nhật";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // grbInfo
            // 
            this.grbInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbInfo.Controls.Add(this.cbbMineral);
            this.grbInfo.Controls.Add(this.label9);
            this.grbInfo.Controls.Add(this.btnGetLicensePlate);
            this.grbInfo.Controls.Add(this.txtUnitName);
            this.grbInfo.Controls.Add(this.label8);
            this.grbInfo.Controls.Add(this.cbbUnit);
            this.grbInfo.Controls.Add(this.txtTypeProduct);
            this.grbInfo.Controls.Add(this.label7);
            this.grbInfo.Controls.Add(this.txtProportion);
            this.grbInfo.Controls.Add(this.label6);
            this.grbInfo.Controls.Add(this.txtPriceOutput);
            this.grbInfo.Controls.Add(this.label5);
            this.grbInfo.Controls.Add(this.txtPriceInput);
            this.grbInfo.Controls.Add(this.label4);
            this.grbInfo.Controls.Add(this.label3);
            this.grbInfo.Controls.Add(this.txtName);
            this.grbInfo.Controls.Add(this.txtCode);
            this.grbInfo.Controls.Add(this.label2);
            this.grbInfo.Enabled = false;
            this.grbInfo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbInfo.Location = new System.Drawing.Point(6, 367);
            this.grbInfo.Name = "grbInfo";
            this.grbInfo.Size = new System.Drawing.Size(988, 140);
            this.grbInfo.TabIndex = 21;
            this.grbInfo.TabStop = false;
            this.grbInfo.Text = "Thông tin hàng hóa";
            // 
            // cbbMineral
            // 
            this.cbbMineral.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbMineral.BackColor = System.Drawing.Color.White;
            this.cbbMineral.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMineral.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbMineral.Font = new System.Drawing.Font("Arial", 9F);
            this.cbbMineral.FormattingEnabled = true;
            this.cbbMineral.Items.AddRange(new object[] {
            "------",
            "DAT",
            "DA",
            "CAT",
            "SOI",
            "SAT",
            "THIEC",
            "DONG"});
            this.cbbMineral.Location = new System.Drawing.Point(608, 100);
            this.cbbMineral.Name = "cbbMineral";
            this.cbbMineral.Size = new System.Drawing.Size(365, 23);
            this.cbbMineral.TabIndex = 19;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 9F);
            this.label9.Location = new System.Drawing.Point(501, 103);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(102, 15);
            this.label9.TabIndex = 18;
            this.label9.Text = "Loại khoáng sản:";
            // 
            // btnGetLicensePlate
            // 
            this.btnGetLicensePlate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGetLicensePlate.BackColor = System.Drawing.Color.Transparent;
            this.btnGetLicensePlate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGetLicensePlate.FlatAppearance.BorderSize = 0;
            this.btnGetLicensePlate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetLicensePlate.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetLicensePlate.Image = ((System.Drawing.Image)(resources.GetObject("btnGetLicensePlate.Image")));
            this.btnGetLicensePlate.Location = new System.Drawing.Point(953, 48);
            this.btnGetLicensePlate.Name = "btnGetLicensePlate";
            this.btnGetLicensePlate.Size = new System.Drawing.Size(18, 19);
            this.btnGetLicensePlate.TabIndex = 17;
            this.btnGetLicensePlate.UseVisualStyleBackColor = false;
            this.btnGetLicensePlate.Click += new System.EventHandler(this.btnGetLicensePlate_Click);
            // 
            // txtUnitName
            // 
            this.txtUnitName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUnitName.BackColor = System.Drawing.Color.White;
            this.txtUnitName.Font = new System.Drawing.Font("Arial", 9F);
            this.txtUnitName.Location = new System.Drawing.Point(607, 47);
            this.txtUnitName.Name = "txtUnitName";
            this.txtUnitName.Size = new System.Drawing.Size(366, 21);
            this.txtUnitName.TabIndex = 16;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 9F);
            this.label8.Location = new System.Drawing.Point(429, 50);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(174, 15);
            this.label8.TabIndex = 15;
            this.label8.Text = "Thêm đơn vị tính vào hệ thống:";
            // 
            // cbbUnit
            // 
            this.cbbUnit.BackColor = System.Drawing.Color.White;
            this.cbbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbUnit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbUnit.Font = new System.Drawing.Font("Arial", 9F);
            this.cbbUnit.FormattingEnabled = true;
            this.cbbUnit.Location = new System.Drawing.Point(91, 46);
            this.cbbUnit.Name = "cbbUnit";
            this.cbbUnit.Size = new System.Drawing.Size(181, 23);
            this.cbbUnit.TabIndex = 6;
            // 
            // txtTypeProduct
            // 
            this.txtTypeProduct.BackColor = System.Drawing.Color.White;
            this.txtTypeProduct.Font = new System.Drawing.Font("Arial", 9F);
            this.txtTypeProduct.Location = new System.Drawing.Point(91, 100);
            this.txtTypeProduct.Name = "txtTypeProduct";
            this.txtTypeProduct.Size = new System.Drawing.Size(181, 21);
            this.txtTypeProduct.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 9F);
            this.label7.Location = new System.Drawing.Point(25, 103);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 15);
            this.label7.TabIndex = 12;
            this.label7.Text = "Phân loại:";
            // 
            // txtProportion
            // 
            this.txtProportion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProportion.BackColor = System.Drawing.Color.White;
            this.txtProportion.Font = new System.Drawing.Font("Arial", 9F);
            this.txtProportion.Location = new System.Drawing.Point(607, 74);
            this.txtProportion.Name = "txtProportion";
            this.txtProportion.Size = new System.Drawing.Size(366, 21);
            this.txtProportion.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 9F);
            this.label6.Location = new System.Drawing.Point(550, 77);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 15);
            this.label6.TabIndex = 10;
            this.label6.Text = "Tỷ trọng:";
            // 
            // txtPriceOutput
            // 
            this.txtPriceOutput.BackColor = System.Drawing.Color.White;
            this.txtPriceOutput.Font = new System.Drawing.Font("Arial", 9F);
            this.txtPriceOutput.Location = new System.Drawing.Point(370, 74);
            this.txtPriceOutput.Name = "txtPriceOutput";
            this.txtPriceOutput.Size = new System.Drawing.Size(160, 21);
            this.txtPriceOutput.TabIndex = 8;
            this.txtPriceOutput.Leave += new System.EventHandler(this.txtPriceOutput_Leave);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 9F);
            this.label5.Location = new System.Drawing.Point(288, 77);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 15);
            this.label5.TabIndex = 7;
            this.label5.Text = "Giá xuất bán:";
            // 
            // txtPriceInput
            // 
            this.txtPriceInput.BackColor = System.Drawing.Color.White;
            this.txtPriceInput.Font = new System.Drawing.Font("Arial", 9F);
            this.txtPriceInput.Location = new System.Drawing.Point(91, 74);
            this.txtPriceInput.Name = "txtPriceInput";
            this.txtPriceInput.Size = new System.Drawing.Size(181, 21);
            this.txtPriceInput.TabIndex = 7;
            this.txtPriceInput.Leave += new System.EventHandler(this.txtPriceInput_Leave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 9F);
            this.label4.Location = new System.Drawing.Point(27, 77);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 15);
            this.label4.TabIndex = 5;
            this.label4.Text = "Giá nhập:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F);
            this.label3.Location = new System.Drawing.Point(19, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Đơn vị tính:";
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.BackColor = System.Drawing.Color.White;
            this.txtName.Font = new System.Drawing.Font("Arial", 9F);
            this.txtName.Location = new System.Drawing.Point(273, 20);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(700, 21);
            this.txtName.TabIndex = 5;
            // 
            // txtCode
            // 
            this.txtCode.BackColor = System.Drawing.Color.White;
            this.txtCode.Font = new System.Drawing.Font("Arial", 9F);
            this.txtCode.Location = new System.Drawing.Point(91, 20);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(181, 21);
            this.txtCode.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9F);
            this.label2.Location = new System.Drawing.Point(35, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "Số hiệu:";
            // 
            // btnSearchProduct
            // 
            this.btnSearchProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchProduct.BackColor = System.Drawing.Color.White;
            this.btnSearchProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchProduct.FlatAppearance.BorderSize = 0;
            this.btnSearchProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchProduct.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchProduct.Image = ((System.Drawing.Image)(resources.GetObject("btnSearchProduct.Image")));
            this.btnSearchProduct.Location = new System.Drawing.Point(950, 26);
            this.btnSearchProduct.Name = "btnSearchProduct";
            this.btnSearchProduct.Size = new System.Drawing.Size(20, 16);
            this.btnSearchProduct.TabIndex = 2;
            this.btnSearchProduct.UseVisualStyleBackColor = false;
            this.btnSearchProduct.Click += new System.EventHandler(this.btnSearchPartner_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Từ khóa tìm kiếm:";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKeyword.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKeyword.Location = new System.Drawing.Point(120, 24);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(853, 21);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKeyword_KeyDown);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.btnSearchProduct);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtKeyword);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(6, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(988, 64);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin tìm kiếm";
            // 
            // dgvProduct
            // 
            this.dgvProduct.AllowUserToAddRows = false;
            this.dgvProduct.AllowUserToDeleteRows = false;
            this.dgvProduct.AllowUserToResizeColumns = false;
            this.dgvProduct.AllowUserToResizeRows = false;
            this.dgvProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProduct.BackgroundColor = System.Drawing.Color.White;
            this.dgvProduct.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvProduct.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProduct.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvProduct.ColumnHeadersHeight = 26;
            this.dgvProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProduct.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvProductId,
            this.dgvProductCode,
            this.dgvProductName,
            this.dgvProductUnitId,
            this.dgvProductUnitName,
            this.dgvProducProportion,
            this.dgvProducPriceInput,
            this.dgvProductPriceOutput,
            this.dgvProducTypeProduct,
            this.dgvProducCompanyId,
            this.clmMineralCode});
            this.dgvProduct.EnableHeadersVisualStyles = false;
            this.dgvProduct.Location = new System.Drawing.Point(6, 75);
            this.dgvProduct.MultiSelect = false;
            this.dgvProduct.Name = "dgvProduct";
            this.dgvProduct.ReadOnly = true;
            this.dgvProduct.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvProduct.RowHeadersWidth = 30;
            this.dgvProduct.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvProduct.RowTemplate.Height = 24;
            this.dgvProduct.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProduct.Size = new System.Drawing.Size(988, 286);
            this.dgvProduct.TabIndex = 3;
            this.dgvProduct.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProduct_CellDoubleClick);
            this.dgvProduct.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProduct_CellEnter);
            // 
            // dgvProductId
            // 
            this.dgvProductId.DataPropertyName = "id";
            this.dgvProductId.HeaderText = "id";
            this.dgvProductId.Name = "dgvProductId";
            this.dgvProductId.ReadOnly = true;
            this.dgvProductId.Visible = false;
            // 
            // dgvProductCode
            // 
            this.dgvProductCode.DataPropertyName = "code";
            this.dgvProductCode.HeaderText = "Số hiệu";
            this.dgvProductCode.Name = "dgvProductCode";
            this.dgvProductCode.ReadOnly = true;
            this.dgvProductCode.Width = 90;
            // 
            // dgvProductName
            // 
            this.dgvProductName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvProductName.DataPropertyName = "name";
            this.dgvProductName.HeaderText = "Hàng hóa";
            this.dgvProductName.Name = "dgvProductName";
            this.dgvProductName.ReadOnly = true;
            // 
            // dgvProductUnitId
            // 
            this.dgvProductUnitId.DataPropertyName = "unitId";
            this.dgvProductUnitId.HeaderText = "unitId";
            this.dgvProductUnitId.Name = "dgvProductUnitId";
            this.dgvProductUnitId.ReadOnly = true;
            this.dgvProductUnitId.Visible = false;
            // 
            // dgvProductUnitName
            // 
            this.dgvProductUnitName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvProductUnitName.DataPropertyName = "unitName";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvProductUnitName.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvProductUnitName.HeaderText = "Đơn vị tính";
            this.dgvProductUnitName.Name = "dgvProductUnitName";
            this.dgvProductUnitName.ReadOnly = true;
            this.dgvProductUnitName.Width = 75;
            // 
            // dgvProducProportion
            // 
            this.dgvProducProportion.DataPropertyName = "proportion";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.NullValue = null;
            this.dgvProducProportion.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvProducProportion.HeaderText = "Tỷ trọng";
            this.dgvProducProportion.Name = "dgvProducProportion";
            this.dgvProducProportion.ReadOnly = true;
            this.dgvProducProportion.Width = 60;
            // 
            // dgvProducPriceInput
            // 
            this.dgvProducPriceInput.DataPropertyName = "priceInput";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            dataGridViewCellStyle4.NullValue = null;
            this.dgvProducPriceInput.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvProducPriceInput.HeaderText = "  Giá nhập";
            this.dgvProducPriceInput.Name = "dgvProducPriceInput";
            this.dgvProducPriceInput.ReadOnly = true;
            this.dgvProducPriceInput.Width = 80;
            // 
            // dgvProductPriceOutput
            // 
            this.dgvProductPriceOutput.DataPropertyName = "priceOutput";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N0";
            dataGridViewCellStyle5.NullValue = null;
            this.dgvProductPriceOutput.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvProductPriceOutput.HeaderText = "  Giá xuất";
            this.dgvProductPriceOutput.Name = "dgvProductPriceOutput";
            this.dgvProductPriceOutput.ReadOnly = true;
            this.dgvProductPriceOutput.Width = 80;
            // 
            // dgvProducTypeProduct
            // 
            this.dgvProducTypeProduct.DataPropertyName = "typeProduct";
            this.dgvProducTypeProduct.HeaderText = "typeProduct";
            this.dgvProducTypeProduct.Name = "dgvProducTypeProduct";
            this.dgvProducTypeProduct.ReadOnly = true;
            this.dgvProducTypeProduct.Visible = false;
            // 
            // dgvProducCompanyId
            // 
            this.dgvProducCompanyId.DataPropertyName = "companyId";
            this.dgvProducCompanyId.HeaderText = "companyId";
            this.dgvProducCompanyId.Name = "dgvProducCompanyId";
            this.dgvProducCompanyId.ReadOnly = true;
            this.dgvProducCompanyId.Visible = false;
            // 
            // clmMineralCode
            // 
            this.clmMineralCode.DataPropertyName = "MineralCode";
            this.clmMineralCode.HeaderText = "MineralCode";
            this.clmMineralCode.Name = "clmMineralCode";
            this.clmMineralCode.ReadOnly = true;
            this.clmMineralCode.Visible = false;
            // 
            // frmDirProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.dgvProduct);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnDel);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.grbInfo);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "frmDirProduct";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sản phẩm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmDirProduct_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmDirProduct_KeyDown);
            this.grbInfo.ResumeLayout(false);
            this.grbInfo.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduct)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.GroupBox grbInfo;
        private System.Windows.Forms.TextBox txtPriceOutput;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPriceInput;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSearchProduct;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvProduct;
        private System.Windows.Forms.TextBox txtTypeProduct;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtProportion;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbbUnit;
        private System.Windows.Forms.TextBox txtUnitName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnGetLicensePlate;
        private System.Windows.Forms.ComboBox cbbMineral;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProductId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProductCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProductUnitId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProductUnitName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProducProportion;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProducPriceInput;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProductPriceOutput;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProducTypeProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvProducCompanyId;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmMineralCode;
    }
}