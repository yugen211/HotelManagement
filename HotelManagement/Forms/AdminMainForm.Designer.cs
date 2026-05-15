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
      this.menuStrip1 = new System.Windows.Forms.MenuStrip();
      this.manageUsersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.manageRoomsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.manageGuestsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.manageBookingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.checkInToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.checkOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.manageCleaningToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.manageEmployeesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.financialReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.menuStrip1.SuspendLayout();
      this.SuspendLayout();
      // 
      // menuStrip1
      // 
      this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Left;
      this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F);
      this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
      this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manageUsersToolStripMenuItem,
            this.manageRoomsToolStripMenuItem,
            this.manageGuestsToolStripMenuItem,
            this.manageBookingsToolStripMenuItem,
            this.checkInToolStripMenuItem,
            this.checkOutToolStripMenuItem,
            this.manageCleaningToolStripMenuItem,
            this.manageEmployeesToolStripMenuItem,
            this.financialReportsToolStripMenuItem});
      this.menuStrip1.Location = new System.Drawing.Point(0, 0);
      this.menuStrip1.Name = "menuStrip1";
      this.menuStrip1.Size = new System.Drawing.Size(269, 262);
      this.menuStrip1.TabIndex = 0;
      this.menuStrip1.Text = "menuStrip1";
      // 
      // manageUsersToolStripMenuItem
      // 
      this.manageUsersToolStripMenuItem.Name = "manageUsersToolStripMenuItem";
      this.manageUsersToolStripMenuItem.Size = new System.Drawing.Size(256, 27);
      this.manageUsersToolStripMenuItem.Text = "Управление пользователями";
      this.manageUsersToolStripMenuItem.Click += new System.EventHandler(this.manageUsersToolStripMenuItem_Click);
      // 
      // manageRoomsToolStripMenuItem
      // 
      this.manageRoomsToolStripMenuItem.Name = "manageRoomsToolStripMenuItem";
      this.manageRoomsToolStripMenuItem.Size = new System.Drawing.Size(256, 27);
      this.manageRoomsToolStripMenuItem.Text = "Управление номерами";
      this.manageRoomsToolStripMenuItem.Click += new System.EventHandler(this.manageRoomsToolStripMenuItem_Click);
      // 
      // manageGuestsToolStripMenuItem
      // 
      this.manageGuestsToolStripMenuItem.Name = "manageGuestsToolStripMenuItem";
      this.manageGuestsToolStripMenuItem.Size = new System.Drawing.Size(256, 27);
      this.manageGuestsToolStripMenuItem.Text = "Управление гостями";
      this.manageGuestsToolStripMenuItem.Click += new System.EventHandler(this.manageGuestsToolStripMenuItem_Click);
      // 
      // manageBookingsToolStripMenuItem
      // 
      this.manageBookingsToolStripMenuItem.Name = "manageBookingsToolStripMenuItem";
      this.manageBookingsToolStripMenuItem.Size = new System.Drawing.Size(256, 27);
      this.manageBookingsToolStripMenuItem.Text = "Управление бронированиями";
      this.manageBookingsToolStripMenuItem.Click += new System.EventHandler(this.manageBookingsToolStripMenuItem_Click);
      // 
      // checkInToolStripMenuItem
      // 
      this.checkInToolStripMenuItem.Name = "checkInToolStripMenuItem";
      this.checkInToolStripMenuItem.Size = new System.Drawing.Size(256, 27);
      this.checkInToolStripMenuItem.Text = "Заселение";
      this.checkInToolStripMenuItem.Click += new System.EventHandler(this.checkInToolStripMenuItem_Click);
      // 
      // checkOutToolStripMenuItem
      // 
      this.checkOutToolStripMenuItem.Name = "checkOutToolStripMenuItem";
      this.checkOutToolStripMenuItem.Size = new System.Drawing.Size(256, 27);
      this.checkOutToolStripMenuItem.Text = "Выселение";
      this.checkOutToolStripMenuItem.Click += new System.EventHandler(this.checkOutToolStripMenuItem_Click);
      // 
      // manageCleaningToolStripMenuItem
      // 
      this.manageCleaningToolStripMenuItem.Name = "manageCleaningToolStripMenuItem";
      this.manageCleaningToolStripMenuItem.Size = new System.Drawing.Size(256, 27);
      this.manageCleaningToolStripMenuItem.Text = "Управление уборкой";
      this.manageCleaningToolStripMenuItem.Click += new System.EventHandler(this.manageCleaningToolStripMenuItem_Click);
      // 
      // manageEmployeesToolStripMenuItem
      // 
      this.manageEmployeesToolStripMenuItem.Name = "manageEmployeesToolStripMenuItem";
      this.manageEmployeesToolStripMenuItem.Size = new System.Drawing.Size(256, 27);
      this.manageEmployeesToolStripMenuItem.Text = "Управление сотрудниками";
      this.manageEmployeesToolStripMenuItem.Click += new System.EventHandler(this.manageEmployeesToolStripMenuItem_Click);
      // 
      // financialReportsToolStripMenuItem
      // 
      this.financialReportsToolStripMenuItem.Name = "financialReportsToolStripMenuItem";
      this.financialReportsToolStripMenuItem.Size = new System.Drawing.Size(256, 27);
      this.financialReportsToolStripMenuItem.Text = "Финансовые отчёты";
      this.financialReportsToolStripMenuItem.Click += new System.EventHandler(this.financialReportsToolStripMenuItem_Click);
      // 
      // AdminMainForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(282, 262);
      this.Controls.Add(this.menuStrip1);
      this.MainMenuStrip = this.menuStrip1;
      this.Name = "AdminMainForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "AdminMainForm";
      this.menuStrip1.ResumeLayout(false);
      this.menuStrip1.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem manageUsersToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem manageRoomsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem manageGuestsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem manageBookingsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem checkInToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem checkOutToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem manageCleaningToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem manageEmployeesToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem financialReportsToolStripMenuItem;
  }
}