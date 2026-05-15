namespace HotelManagement.Forms {
  partial class GuestEditForm {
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
      this.lblFullName = new System.Windows.Forms.Label();
      this.txtFullName = new System.Windows.Forms.TextBox();
      this.lblPhone = new System.Windows.Forms.Label();
      this.txtPhone = new System.Windows.Forms.TextBox();
      this.lblPassport = new System.Windows.Forms.Label();
      this.txtPassport = new System.Windows.Forms.TextBox();
      this.btnSave = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // lblFullName
      // 
      this.lblFullName.AutoSize = true;
      this.lblFullName.Location = new System.Drawing.Point(20, 20);
      this.lblFullName.Name = "lblFullName";
      this.lblFullName.Size = new System.Drawing.Size(41, 16);
      this.lblFullName.TabIndex = 0;
      this.lblFullName.Text = "ФИО:";
      // 
      // txtFullName
      // 
      this.txtFullName.Location = new System.Drawing.Point(100, 17);
      this.txtFullName.Name = "txtFullName";
      this.txtFullName.Size = new System.Drawing.Size(200, 22);
      this.txtFullName.TabIndex = 1;
      // 
      // lblPhone
      // 
      this.lblPhone.AutoSize = true;
      this.lblPhone.Location = new System.Drawing.Point(20, 60);
      this.lblPhone.Name = "lblPhone";
      this.lblPhone.Size = new System.Drawing.Size(70, 16);
      this.lblPhone.TabIndex = 2;
      this.lblPhone.Text = "Телефон:";
      // 
      // txtPhone
      // 
      this.txtPhone.Location = new System.Drawing.Point(100, 57);
      this.txtPhone.Name = "txtPhone";
      this.txtPhone.Size = new System.Drawing.Size(200, 22);
      this.txtPhone.TabIndex = 3;
      // 
      // lblPassport
      // 
      this.lblPassport.AutoSize = true;
      this.lblPassport.Location = new System.Drawing.Point(20, 100);
      this.lblPassport.Name = "lblPassport";
      this.lblPassport.Size = new System.Drawing.Size(66, 16);
      this.lblPassport.TabIndex = 4;
      this.lblPassport.Text = "Паспорт:";
      // 
      // txtPassport
      // 
      this.txtPassport.Location = new System.Drawing.Point(100, 97);
      this.txtPassport.Name = "txtPassport";
      this.txtPassport.Size = new System.Drawing.Size(200, 22);
      this.txtPassport.TabIndex = 5;
      // 
      // btnSave
      // 
      this.btnSave.Location = new System.Drawing.Point(50, 150);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new System.Drawing.Size(100, 45);
      this.btnSave.TabIndex = 6;
      this.btnSave.Text = "Сохранить";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(190, 150);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(100, 45);
      this.btnCancel.TabIndex = 7;
      this.btnCancel.Text = "Отмена";
      this.btnCancel.UseVisualStyleBackColor = true;
      // 
      // GuestEditForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(332, 203);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnSave);
      this.Controls.Add(this.txtPassport);
      this.Controls.Add(this.lblPassport);
      this.Controls.Add(this.txtPhone);
      this.Controls.Add(this.lblPhone);
      this.Controls.Add(this.txtFullName);
      this.Controls.Add(this.lblFullName);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "GuestEditForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "GuestEditForm";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label lblFullName;
    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblPassport;
    private System.Windows.Forms.TextBox txtPassport;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
  }
}