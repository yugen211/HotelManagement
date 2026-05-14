namespace HotelManagement.Forms {
  partial class AdminMainForm {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      this.dgvUsers = new System.Windows.Forms.DataGridView();
      this.btnAddUser = new System.Windows.Forms.Button();
      this.btnEditUser = new System.Windows.Forms.Button();
      this.btnUnblock = new System.Windows.Forms.Button();
      this.groupBoxReport = new System.Windows.Forms.GroupBox();
      this.lblOccupancy = new System.Windows.Forms.Label();
      this.btnRefreshOccupancy = new System.Windows.Forms.Button();
      ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
      this.SuspendLayout();
      // 
      // dgvUsers
      // 
      this.dgvUsers.AllowUserToAddRows = false;
      this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvUsers.Location = new System.Drawing.Point(12, 18);
      this.dgvUsers.MultiSelect = false;
      this.dgvUsers.Name = "dgvUsers";
      this.dgvUsers.ReadOnly = true;
      this.dgvUsers.RowHeadersWidth = 51;
      this.dgvUsers.RowTemplate.Height = 24;
      this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.dgvUsers.Size = new System.Drawing.Size(600, 300);
      this.dgvUsers.TabIndex = 0;
      // 
      // btnAddUser
      // 
      this.btnAddUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.btnAddUser.Location = new System.Drawing.Point(12, 332);
      this.btnAddUser.Name = "btnAddUser";
      this.btnAddUser.Size = new System.Drawing.Size(100, 45);
      this.btnAddUser.TabIndex = 1;
      this.btnAddUser.Text = "Добавить";
      this.btnAddUser.UseVisualStyleBackColor = true;
      this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
      // 
      // btnEditUser
      // 
      this.btnEditUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.btnEditUser.Location = new System.Drawing.Point(120, 332);
      this.btnEditUser.Name = "btnEditUser";
      this.btnEditUser.Size = new System.Drawing.Size(125, 45);
      this.btnEditUser.TabIndex = 2;
      this.btnEditUser.Text = "Редактировать";
      this.btnEditUser.UseVisualStyleBackColor = true;
      this.btnEditUser.Click += new System.EventHandler(this.btnEditUser_Click);
      // 
      // btnUnblock
      // 
      this.btnUnblock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.btnUnblock.Location = new System.Drawing.Point(255, 332);
      this.btnUnblock.Name = "btnUnblock";
      this.btnUnblock.Size = new System.Drawing.Size(140, 45);
      this.btnUnblock.TabIndex = 3;
      this.btnUnblock.Text = "Разблокировать";
      this.btnUnblock.UseVisualStyleBackColor = true;
      this.btnUnblock.Click += new System.EventHandler(this.btnUnblock_Click);
      // 
      // groupBoxReport
      // 
      this.groupBoxReport.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.groupBoxReport.Location = new System.Drawing.Point(12, 382);
      this.groupBoxReport.Name = "groupBoxReport";
      this.groupBoxReport.Size = new System.Drawing.Size(600, 100);
      this.groupBoxReport.TabIndex = 4;
      this.groupBoxReport.TabStop = false;
      this.groupBoxReport.Text = "Отчёт о загрузке";
      // 
      // lblOccupancy
      // 
      this.lblOccupancy.AutoSize = true;
      this.lblOccupancy.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.lblOccupancy.Location = new System.Drawing.Point(20, 412);
      this.lblOccupancy.Name = "lblOccupancy";
      this.lblOccupancy.Size = new System.Drawing.Size(175, 16);
      this.lblOccupancy.TabIndex = 5;
      this.lblOccupancy.Text = "Процент загрузки: --%";
      // 
      // btnRefreshOccupancy
      // 
      this.btnRefreshOccupancy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btnRefreshOccupancy.Location = new System.Drawing.Point(500, 402);
      this.btnRefreshOccupancy.Name = "btnRefreshOccupancy";
      this.btnRefreshOccupancy.Size = new System.Drawing.Size(90, 35);
      this.btnRefreshOccupancy.TabIndex = 6;
      this.btnRefreshOccupancy.Text = "Обновить";
      this.btnRefreshOccupancy.UseVisualStyleBackColor = true;
      this.btnRefreshOccupancy.Click += new System.EventHandler(this.btnRefreshOccupancy_Click);
      // 
      // AdminMainForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(632, 503);
      this.Controls.Add(this.btnRefreshOccupancy);
      this.Controls.Add(this.lblOccupancy);
      this.Controls.Add(this.groupBoxReport);
      this.Controls.Add(this.btnUnblock);
      this.Controls.Add(this.btnEditUser);
      this.Controls.Add(this.btnAddUser);
      this.Controls.Add(this.dgvUsers);
      this.Name = "AdminMainForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "AdminMainForm";
      ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.DataGridView dgvUsers;
    private System.Windows.Forms.Button btnAddUser;
    private System.Windows.Forms.Button btnEditUser;
    private System.Windows.Forms.Button btnUnblock;
    private System.Windows.Forms.GroupBox groupBoxReport;
    private System.Windows.Forms.Label lblOccupancy;
    private System.Windows.Forms.Button btnRefreshOccupancy;
  }
}