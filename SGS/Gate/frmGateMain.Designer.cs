
namespace SGS
{
    partial class frmGateMain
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.button6 = new System.Windows.Forms.Button();
            this.btnGateRepVehicles = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnMain = new System.Windows.Forms.Button();
            this.btnConfigManager = new System.Windows.Forms.Button();
            this.btnConfig = new System.Windows.Forms.Button();
            this.btnGateHistory = new System.Windows.Forms.Button();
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
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.splitContainer1.Panel1.Controls.Add(this.button6);
            this.splitContainer1.Panel1.Controls.Add(this.btnGateRepVehicles);
            this.splitContainer1.Panel1.Controls.Add(this.button1);
            this.splitContainer1.Panel1.Controls.Add(this.btnMain);
            this.splitContainer1.Panel1.Controls.Add(this.btnConfigManager);
            this.splitContainer1.Panel1.Controls.Add(this.btnConfig);
            this.splitContainer1.Panel1.Controls.Add(this.btnGateHistory);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.splitContainer1_Panel2_ControlRemoved);
            this.splitContainer1.Size = new System.Drawing.Size(1000, 550);
            this.splitContainer1.SplitterDistance = 205;
            this.splitContainer1.TabIndex = 1;
            // 
            // button6
            // 
            this.button6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button6.FlatAppearance.BorderSize = 0;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.ForeColor = System.Drawing.Color.White;
            this.button6.Location = new System.Drawing.Point(0, 441);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(205, 40);
            this.button6.TabIndex = 10;
            this.button6.Text = "  +  Cấu hình, cài đặt";
            this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button6.UseVisualStyleBackColor = false;
            // 
            // btnGateRepVehicles
            // 
            this.btnGateRepVehicles.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGateRepVehicles.FlatAppearance.BorderSize = 0;
            this.btnGateRepVehicles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGateRepVehicles.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGateRepVehicles.ForeColor = System.Drawing.Color.White;
            this.btnGateRepVehicles.Location = new System.Drawing.Point(0, 125);
            this.btnGateRepVehicles.Name = "btnGateRepVehicles";
            this.btnGateRepVehicles.Size = new System.Drawing.Size(205, 35);
            this.btnGateRepVehicles.TabIndex = 6;
            this.btnGateRepVehicles.Text = "     Báo cáo vào, ra theo xe";
            this.btnGateRepVehicles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGateRepVehicles.UseVisualStyleBackColor = true;
            this.btnGateRepVehicles.Click += new System.EventHandler(this.btnGateRepVehicles_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(0, 85);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(205, 40);
            this.button1.TabIndex = 5;
            this.button1.Text = "  +  Báo cáo";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnMain
            // 
            this.btnMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnMain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMain.FlatAppearance.BorderSize = 0;
            this.btnMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMain.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMain.ForeColor = System.Drawing.Color.White;
            this.btnMain.Location = new System.Drawing.Point(0, 0);
            this.btnMain.Name = "btnMain";
            this.btnMain.Size = new System.Drawing.Size(205, 50);
            this.btnMain.TabIndex = 0;
            this.btnMain.Text = "  +  Quản lý vào, ra";
            this.btnMain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMain.UseVisualStyleBackColor = false;
            // 
            // btnConfigManager
            // 
            this.btnConfigManager.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnConfigManager.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfigManager.FlatAppearance.BorderSize = 0;
            this.btnConfigManager.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfigManager.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfigManager.ForeColor = System.Drawing.Color.White;
            this.btnConfigManager.Location = new System.Drawing.Point(0, 515);
            this.btnConfigManager.Name = "btnConfigManager";
            this.btnConfigManager.Size = new System.Drawing.Size(205, 35);
            this.btnConfigManager.TabIndex = 4;
            this.btnConfigManager.Text = "     Cấu hình quản trị";
            this.btnConfigManager.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConfigManager.UseVisualStyleBackColor = true;
            this.btnConfigManager.Click += new System.EventHandler(this.btnConfigManager_Click);
            // 
            // btnConfig
            // 
            this.btnConfig.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnConfig.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfig.FlatAppearance.BorderSize = 0;
            this.btnConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfig.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfig.ForeColor = System.Drawing.Color.White;
            this.btnConfig.Location = new System.Drawing.Point(0, 481);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(205, 35);
            this.btnConfig.TabIndex = 3;
            this.btnConfig.Text = "     Cấu hình thiết bị";
            this.btnConfig.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConfig.UseVisualStyleBackColor = true;
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            // 
            // btnGateHistory
            // 
            this.btnGateHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGateHistory.FlatAppearance.BorderSize = 0;
            this.btnGateHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGateHistory.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGateHistory.ForeColor = System.Drawing.Color.White;
            this.btnGateHistory.Location = new System.Drawing.Point(0, 50);
            this.btnGateHistory.Name = "btnGateHistory";
            this.btnGateHistory.Size = new System.Drawing.Size(205, 35);
            this.btnGateHistory.TabIndex = 1;
            this.btnGateHistory.Text = "     Lịch sử, vào ra";
            this.btnGateHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGateHistory.UseVisualStyleBackColor = true;
            this.btnGateHistory.Click += new System.EventHandler(this.btnGateHistory_Click);
            // 
            // frmGateMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.splitContainer1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "frmGateMain";
            this.ShowInTaskbar = false;
            this.Text = "Quản lý vào, ra";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmGateMain_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button btnGateRepVehicles;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnMain;
        private System.Windows.Forms.Button btnConfigManager;
        private System.Windows.Forms.Button btnConfig;
        private System.Windows.Forms.Button btnGateHistory;
    }
}