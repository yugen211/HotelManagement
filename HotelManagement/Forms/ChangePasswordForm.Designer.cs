namespace HotelManagement.Forms {
  partial class ChangePasswordForm {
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
      this.lblOldPassword = new System.Windows.Forms.Label();
      this.txtOldPassword = new System.Windows.Forms.TextBox();
      this.lblNewPassword = new System.Windows.Forms.Label();
      this.txtNewPassword = new System.Windows.Forms.TextBox();
      this.lblConfirmPassword = new System.Windows.Forms.Label();
      this.txtConfirmPassword = new System.Windows.Forms.TextBox();
      this.btnChange = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // lblOldPassword
      // 
      this.lblOldPassword.AutoSize = true;
      this.lblOldPassword.Location = new System.Drawing.Point(30, 30);
      this.lblOldPassword.Name = "lblOldPassword";
      this.lblOldPassword.Size = new System.Drawing.Size(117, 16);
      this.lblOldPassword.TabIndex = 0;
      this.lblOldPassword.Text = "Текущий пароль:";
      // 
      // txtOldPassword
      // 
      this.txtOldPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.txtOldPassword.Location = new System.Drawing.Point(150, 27);
      this.txtOldPassword.Name = "txtOldPassword";
      this.txtOldPassword.Size = new System.Drawing.Size(150, 22);
      this.txtOldPassword.TabIndex = 1;
      this.txtOldPassword.UseSystemPasswordChar = true;
      // 
      // lblNewPassword
      // 
      this.lblNewPassword.AutoSize = true;
      this.lblNewPassword.Location = new System.Drawing.Point(30, 70);
      this.lblNewPassword.Name = "lblNewPassword";
      this.lblNewPassword.Size = new System.Drawing.Size(103, 16);
      this.lblNewPassword.TabIndex = 2;
      this.lblNewPassword.Text = "Новый пароль:";
      // 
      // txtNewPassword
      // 
      this.txtNewPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.txtNewPassword.Location = new System.Drawing.Point(150, 67);
      this.txtNewPassword.Name = "txtNewPassword";
      this.txtNewPassword.Size = new System.Drawing.Size(150, 22);
      this.txtNewPassword.TabIndex = 3;
      this.txtNewPassword.UseSystemPasswordChar = true;
      // 
      // lblConfirmPassword
      // 
      this.lblConfirmPassword.AutoSize = true;
      this.lblConfirmPassword.Location = new System.Drawing.Point(30, 110);
      this.lblConfirmPassword.Name = "lblConfirmPassword";
      this.lblConfirmPassword.Size = new System.Drawing.Size(116, 16);
      this.lblConfirmPassword.TabIndex = 4;
      this.lblConfirmPassword.Text = "Подтверждение:";
      // 
      // txtConfirmPassword
      // 
      this.txtConfirmPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.txtConfirmPassword.Location = new System.Drawing.Point(150, 107);
      this.txtConfirmPassword.Name = "txtConfirmPassword";
      this.txtConfirmPassword.Size = new System.Drawing.Size(150, 22);
      this.txtConfirmPassword.TabIndex = 5;
      this.txtConfirmPassword.UseSystemPasswordChar = true;
      // 
      // btnChange
      // 
      this.btnChange.Location = new System.Drawing.Point(100, 150);
      this.btnChange.Name = "btnChange";
      this.btnChange.Size = new System.Drawing.Size(120, 45);
      this.btnChange.TabIndex = 6;
      this.btnChange.Text = "Сменить пароль";
      this.btnChange.UseVisualStyleBackColor = true;
      this.btnChange.Click += new System.EventHandler(this.btnChange_Click);
      // 
      // ChangePasswordForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(332, 213);
      this.Controls.Add(this.btnChange);
      this.Controls.Add(this.txtConfirmPassword);
      this.Controls.Add(this.lblConfirmPassword);
      this.Controls.Add(this.txtNewPassword);
      this.Controls.Add(this.lblNewPassword);
      this.Controls.Add(this.txtOldPassword);
      this.Controls.Add(this.lblOldPassword);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.Name = "ChangePasswordForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "ChangePasswordForm";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label lblOldPassword;
    private System.Windows.Forms.TextBox txtOldPassword;
    private System.Windows.Forms.Label lblNewPassword;
    private System.Windows.Forms.TextBox txtNewPassword;
    private System.Windows.Forms.Label lblConfirmPassword;
    private System.Windows.Forms.TextBox txtConfirmPassword;
    private System.Windows.Forms.Button btnChange;
  }
}