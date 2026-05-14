namespace HotelManagement.Forms {
  partial class EditUserForm {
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
      this.lblUsername = new System.Windows.Forms.Label();
      this.txtUsername = new System.Windows.Forms.TextBox();
      this.lblRole = new System.Windows.Forms.Label();
      this.cbRole = new System.Windows.Forms.ComboBox();
      this.chkBlocked = new System.Windows.Forms.CheckBox();
      this.chkResetPassword = new System.Windows.Forms.CheckBox();
      this.btnSave = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // lblUsername
      // 
      this.lblUsername.AutoSize = true;
      this.lblUsername.Location = new System.Drawing.Point(20, 20);
      this.lblUsername.Name = "lblUsername";
      this.lblUsername.Size = new System.Drawing.Size(49, 16);
      this.lblUsername.TabIndex = 0;
      this.lblUsername.Text = "Логин:";
      // 
      // txtUsername
      // 
      this.txtUsername.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.txtUsername.Location = new System.Drawing.Point(100, 17);
      this.txtUsername.Name = "txtUsername";
      this.txtUsername.ReadOnly = true;
      this.txtUsername.Size = new System.Drawing.Size(150, 22);
      this.txtUsername.TabIndex = 1;
      // 
      // lblRole
      // 
      this.lblRole.AutoSize = true;
      this.lblRole.Location = new System.Drawing.Point(20, 60);
      this.lblRole.Name = "lblRole";
      this.lblRole.Size = new System.Drawing.Size(42, 16);
      this.lblRole.TabIndex = 2;
      this.lblRole.Text = "Роль:";
      // 
      // cbRole
      // 
      this.cbRole.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.cbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cbRole.FormattingEnabled = true;
      this.cbRole.Items.AddRange(new object[] {
            "Admin",
            "User"});
      this.cbRole.Location = new System.Drawing.Point(100, 57);
      this.cbRole.Name = "cbRole";
      this.cbRole.Size = new System.Drawing.Size(150, 24);
      this.cbRole.TabIndex = 3;
      // 
      // chkBlocked
      // 
      this.chkBlocked.AutoSize = true;
      this.chkBlocked.Location = new System.Drawing.Point(20, 100);
      this.chkBlocked.Name = "chkBlocked";
      this.chkBlocked.Size = new System.Drawing.Size(125, 20);
      this.chkBlocked.TabIndex = 4;
      this.chkBlocked.Text = "Заблокирован";
      this.chkBlocked.UseVisualStyleBackColor = true;
      // 
      // chkResetPassword
      // 
      this.chkResetPassword.AutoSize = true;
      this.chkResetPassword.Location = new System.Drawing.Point(20, 130);
      this.chkResetPassword.Name = "chkResetPassword";
      this.chkResetPassword.Size = new System.Drawing.Size(203, 20);
      this.chkResetPassword.TabIndex = 5;
      this.chkResetPassword.Text = "Сбросить пароль (temp123)";
      this.chkResetPassword.UseVisualStyleBackColor = true;
      // 
      // btnSave
      // 
      this.btnSave.Location = new System.Drawing.Point(60, 170);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new System.Drawing.Size(90, 30);
      this.btnSave.TabIndex = 6;
      this.btnSave.Text = "Сохранить";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
      // 
      // btnCancel
      // 
      this.btnCancel.Location = new System.Drawing.Point(160, 170);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 30);
      this.btnCancel.TabIndex = 7;
      this.btnCancel.Text = "Отмена";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // EditUserForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(302, 203);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnSave);
      this.Controls.Add(this.chkResetPassword);
      this.Controls.Add(this.chkBlocked);
      this.Controls.Add(this.cbRole);
      this.Controls.Add(this.lblRole);
      this.Controls.Add(this.txtUsername);
      this.Controls.Add(this.lblUsername);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.Name = "EditUserForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "EditUserForm";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label lblUsername;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.Label lblRole;
    private System.Windows.Forms.ComboBox cbRole;
    private System.Windows.Forms.CheckBox chkBlocked;
    private System.Windows.Forms.CheckBox chkResetPassword;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
  }
}