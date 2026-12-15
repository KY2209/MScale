
namespace SGS.Dir
{
    partial class frmDirInOutItem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDirInOutItem));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbbTypeIdSearch = new System.Windows.Forms.ComboBox();
            this.btnSearchPartner = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.dgvDirInOutItem = new System.Windows.Forms.DataGridView();
            this.dgvDirInOutItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDirInOutItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDirInOutItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDirInOutItemCreatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDirInOutItemModifiedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDirInOutItemCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDirInOutItemModifiedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDirInOutItemCompanyId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDirInOutItemNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDirInOutItemTypeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grbInfo = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbTypeId = new System.Windows.Forms.ComboBox();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDirInOutItem)).BeginInit();
            this.grbInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Enabled = false;
            this.btnSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(188, 514);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 21;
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
            this.btnCancel.Location = new System.Drawing.Point(370, 514);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 23;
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
            this.btnDel.Location = new System.Drawing.Point(279, 514);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(90, 30);
            this.btnDel.TabIndex = 22;
            this.btnDel.Text = "Xóa";
            this.btnDel.UseVisualStyleBackColor = true;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(899, 514);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 30);
            this.btnClose.TabIndex = 24;
            this.btnClose.Text = "Đóng [ ESC ]";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(6, 514);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 30);
            this.btnAdd.TabIndex = 19;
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
            this.btnEdit.Location = new System.Drawing.Point(97, 514);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(90, 30);
            this.btnEdit.TabIndex = 20;
            this.btnEdit.Text = "Cập nhật";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.cbbTypeIdSearch);
            this.groupBox1.Controls.Add(this.btnSearchPartner);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtKeyword);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(6, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(988, 64);
            this.groupBox1.TabIndex = 25;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin tìm kiếm";
            // 
            // cbbTypeIdSearch
            // 
            this.cbbTypeIdSearch.BackColor = System.Drawing.Color.White;
            this.cbbTypeIdSearch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTypeIdSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTypeIdSearch.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbTypeIdSearch.FormattingEnabled = true;
            this.cbbTypeIdSearch.Items.AddRange(new object[] {
            "Tất cả khoản thu, chi",
            "Khoản thu",
            "Khoản chi"});
            this.cbbTypeIdSearch.Location = new System.Drawing.Point(119, 23);
            this.cbbTypeIdSearch.Name = "cbbTypeIdSearch";
            this.cbbTypeIdSearch.Size = new System.Drawing.Size(153, 22);
            this.cbbTypeIdSearch.TabIndex = 103;
            this.cbbTypeIdSearch.SelectedIndexChanged += new System.EventHandler(this.cbbTypeIdSearch_SelectedIndexChanged);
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
            this.btnSearchPartner.Location = new System.Drawing.Point(949, 26);
            this.btnSearchPartner.Name = "btnSearchPartner";
            this.btnSearchPartner.Size = new System.Drawing.Size(20, 16);
            this.btnSearchPartner.TabIndex = 2;
            this.btnSearchPartner.UseVisualStyleBackColor = false;
            this.btnSearchPartner.Click += new System.EventHandler(this.btnSearchPartner_Click);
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
            this.txtKeyword.Location = new System.Drawing.Point(276, 24);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(697, 21);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKeyword_KeyDown);
            // 
            // dgvDirInOutItem
            // 
            this.dgvDirInOutItem.AllowUserToAddRows = false;
            this.dgvDirInOutItem.AllowUserToDeleteRows = false;
            this.dgvDirInOutItem.AllowUserToResizeColumns = false;
            this.dgvDirInOutItem.AllowUserToResizeRows = false;
            this.dgvDirInOutItem.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDirInOutItem.BackgroundColor = System.Drawing.Color.White;
            this.dgvDirInOutItem.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvDirInOutItem.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDirInOutItem.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDirInOutItem.ColumnHeadersHeight = 26;
            this.dgvDirInOutItem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDirInOutItem.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvDirInOutItemId,
            this.dgvDirInOutItemCode,
            this.dgvDirInOutItemName,
            this.dgvDirInOutItemCreatedOn,
            this.dgvDirInOutItemModifiedOn,
            this.dgvDirInOutItemCreatedBy,
            this.dgvDirInOutItemModifiedBy,
            this.dgvDirInOutItemCompanyId,
            this.dgvDirInOutItemNote,
            this.dgvDirInOutItemTypeId});
            this.dgvDirInOutItem.EnableHeadersVisualStyles = false;
            this.dgvDirInOutItem.Location = new System.Drawing.Point(6, 76);
            this.dgvDirInOutItem.MultiSelect = false;
            this.dgvDirInOutItem.Name = "dgvDirInOutItem";
            this.dgvDirInOutItem.ReadOnly = true;
            this.dgvDirInOutItem.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvDirInOutItem.RowHeadersWidth = 30;
            this.dgvDirInOutItem.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvDirInOutItem.RowTemplate.Height = 24;
            this.dgvDirInOutItem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDirInOutItem.Size = new System.Drawing.Size(988, 314);
            this.dgvDirInOutItem.TabIndex = 26;
            this.dgvDirInOutItem.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDirInOutItem_CellEnter);
            // 
            // dgvDirInOutItemId
            // 
            this.dgvDirInOutItemId.DataPropertyName = "id";
            this.dgvDirInOutItemId.HeaderText = "id";
            this.dgvDirInOutItemId.Name = "dgvDirInOutItemId";
            this.dgvDirInOutItemId.ReadOnly = true;
            this.dgvDirInOutItemId.Visible = false;
            // 
            // dgvDirInOutItemCode
            // 
            this.dgvDirInOutItemCode.DataPropertyName = "code";
            this.dgvDirInOutItemCode.HeaderText = "Số hiệu";
            this.dgvDirInOutItemCode.Name = "dgvDirInOutItemCode";
            this.dgvDirInOutItemCode.ReadOnly = true;
            this.dgvDirInOutItemCode.Width = 90;
            // 
            // dgvDirInOutItemName
            // 
            this.dgvDirInOutItemName.DataPropertyName = "name";
            this.dgvDirInOutItemName.HeaderText = "Khoản thu/ chi";
            this.dgvDirInOutItemName.Name = "dgvDirInOutItemName";
            this.dgvDirInOutItemName.ReadOnly = true;
            this.dgvDirInOutItemName.Width = 300;
            // 
            // dgvDirInOutItemCreatedOn
            // 
            this.dgvDirInOutItemCreatedOn.DataPropertyName = "createdOn";
            this.dgvDirInOutItemCreatedOn.HeaderText = "createdOn";
            this.dgvDirInOutItemCreatedOn.Name = "dgvDirInOutItemCreatedOn";
            this.dgvDirInOutItemCreatedOn.ReadOnly = true;
            this.dgvDirInOutItemCreatedOn.Visible = false;
            // 
            // dgvDirInOutItemModifiedOn
            // 
            this.dgvDirInOutItemModifiedOn.DataPropertyName = "modifiedOn";
            this.dgvDirInOutItemModifiedOn.HeaderText = "modifiedOn";
            this.dgvDirInOutItemModifiedOn.Name = "dgvDirInOutItemModifiedOn";
            this.dgvDirInOutItemModifiedOn.ReadOnly = true;
            this.dgvDirInOutItemModifiedOn.Visible = false;
            // 
            // dgvDirInOutItemCreatedBy
            // 
            this.dgvDirInOutItemCreatedBy.DataPropertyName = "createdBy";
            this.dgvDirInOutItemCreatedBy.HeaderText = "createdBy";
            this.dgvDirInOutItemCreatedBy.Name = "dgvDirInOutItemCreatedBy";
            this.dgvDirInOutItemCreatedBy.ReadOnly = true;
            this.dgvDirInOutItemCreatedBy.Visible = false;
            // 
            // dgvDirInOutItemModifiedBy
            // 
            this.dgvDirInOutItemModifiedBy.DataPropertyName = "modifiedBy";
            this.dgvDirInOutItemModifiedBy.HeaderText = "modifiedBy";
            this.dgvDirInOutItemModifiedBy.Name = "dgvDirInOutItemModifiedBy";
            this.dgvDirInOutItemModifiedBy.ReadOnly = true;
            this.dgvDirInOutItemModifiedBy.Visible = false;
            // 
            // dgvDirInOutItemCompanyId
            // 
            this.dgvDirInOutItemCompanyId.DataPropertyName = "companyId";
            this.dgvDirInOutItemCompanyId.HeaderText = "companyId";
            this.dgvDirInOutItemCompanyId.Name = "dgvDirInOutItemCompanyId";
            this.dgvDirInOutItemCompanyId.ReadOnly = true;
            this.dgvDirInOutItemCompanyId.Visible = false;
            // 
            // dgvDirInOutItemNote
            // 
            this.dgvDirInOutItemNote.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvDirInOutItemNote.DataPropertyName = "note";
            this.dgvDirInOutItemNote.HeaderText = "Ghi chú";
            this.dgvDirInOutItemNote.Name = "dgvDirInOutItemNote";
            this.dgvDirInOutItemNote.ReadOnly = true;
            // 
            // dgvDirInOutItemTypeId
            // 
            this.dgvDirInOutItemTypeId.DataPropertyName = "typeId";
            this.dgvDirInOutItemTypeId.HeaderText = "typeId";
            this.dgvDirInOutItemTypeId.Name = "dgvDirInOutItemTypeId";
            this.dgvDirInOutItemTypeId.ReadOnly = true;
            this.dgvDirInOutItemTypeId.Visible = false;
            // 
            // grbInfo
            // 
            this.grbInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbInfo.Controls.Add(this.label3);
            this.grbInfo.Controls.Add(this.cbbTypeId);
            this.grbInfo.Controls.Add(this.txtNote);
            this.grbInfo.Controls.Add(this.label8);
            this.grbInfo.Controls.Add(this.txtName);
            this.grbInfo.Controls.Add(this.txtCode);
            this.grbInfo.Controls.Add(this.label2);
            this.grbInfo.Enabled = false;
            this.grbInfo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbInfo.Location = new System.Drawing.Point(6, 393);
            this.grbInfo.Name = "grbInfo";
            this.grbInfo.Size = new System.Drawing.Size(988, 115);
            this.grbInfo.TabIndex = 27;
            this.grbInfo.TabStop = false;
            this.grbInfo.Text = "Thông tin";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F);
            this.label3.Location = new System.Drawing.Point(33, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 15);
            this.label3.TabIndex = 103;
            this.label3.Text = "Thể loại:";
            // 
            // cbbTypeId
            // 
            this.cbbTypeId.BackColor = System.Drawing.Color.White;
            this.cbbTypeId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTypeId.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTypeId.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.cbbTypeId.FormattingEnabled = true;
            this.cbbTypeId.Items.AddRange(new object[] {
            "Khoản thu, chi",
            "Khoản thu",
            "Khoản chi"});
            this.cbbTypeId.Location = new System.Drawing.Point(91, 20);
            this.cbbTypeId.Name = "cbbTypeId";
            this.cbbTypeId.Size = new System.Drawing.Size(181, 23);
            this.cbbTypeId.TabIndex = 102;
            // 
            // txtNote
            // 
            this.txtNote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNote.BackColor = System.Drawing.Color.White;
            this.txtNote.Font = new System.Drawing.Font("Arial", 9F);
            this.txtNote.Location = new System.Drawing.Point(91, 79);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(879, 21);
            this.txtNote.TabIndex = 12;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 9F);
            this.label8.Location = new System.Drawing.Point(35, 82);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 15);
            this.label8.TabIndex = 13;
            this.label8.Text = "Ghi chú:";
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.BackColor = System.Drawing.Color.White;
            this.txtName.Font = new System.Drawing.Font("Arial", 9F);
            this.txtName.Location = new System.Drawing.Point(273, 52);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(697, 21);
            this.txtName.TabIndex = 6;
            // 
            // txtCode
            // 
            this.txtCode.BackColor = System.Drawing.Color.White;
            this.txtCode.Font = new System.Drawing.Font("Arial", 9F);
            this.txtCode.Location = new System.Drawing.Point(91, 52);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(181, 21);
            this.txtCode.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9F);
            this.label2.Location = new System.Drawing.Point(35, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "Số hiệu:";
            // 
            // frmDirInOutItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.grbInfo);
            this.Controls.Add(this.dgvDirInOutItem);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnDel);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "frmDirInOutItem";
            this.ShowInTaskbar = false;
            this.Text = "frmDirInOutItem";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmDirInOutItem_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmDirInOutItem_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDirInOutItem)).EndInit();
            this.grbInfo.ResumeLayout(false);
            this.grbInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSearchPartner;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.DataGridView dgvDirInOutItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirInOutItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirInOutItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirInOutItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirInOutItemCreatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirInOutItemModifiedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirInOutItemCreatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirInOutItemModifiedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirInOutItemCompanyId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirInOutItemNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDirInOutItemTypeId;
        private System.Windows.Forms.GroupBox grbInfo;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbTypeId;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbbTypeIdSearch;
    }
}