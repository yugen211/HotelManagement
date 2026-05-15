namespace HotelManagement.Forms {
  partial class CheckOutForm {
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
      this.label1 = new System.Windows.Forms.Label();
      this.cbBooking = new System.Windows.Forms.ComboBox();
      this.lblInfo = new System.Windows.Forms.Label();
      this.btnCheckOut = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(20, 20);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(107, 16);
      this.label1.TabIndex = 0;
      this.label1.Text = "Бронирование:";
      // 
      // cbBooking
      // 
      this.cbBooking.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cbBooking.FormattingEnabled = true;
      this.cbBooking.Location = new System.Drawing.Point(133, 17);
      this.cbBooking.Name = "cbBooking";
      this.cbBooking.Size = new System.Drawing.Size(200, 24);
      this.cbBooking.TabIndex = 1;
      this.cbBooking.SelectedIndexChanged += new System.EventHandler(this.cbBooking_SelectedIndexChanged);
      // 
      // lblInfo
      // 
      this.lblInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
      this.lblInfo.Location = new System.Drawing.Point(20, 60);
      this.lblInfo.Name = "lblInfo";
      this.lblInfo.Size = new System.Drawing.Size(300, 50);
      this.lblInfo.TabIndex = 2;
      this.lblInfo.Text = "Информация:";
      // 
      // btnCheckOut
      // 
      this.btnCheckOut.Location = new System.Drawing.Point(120, 130);
      this.btnCheckOut.Name = "btnCheckOut";
      this.btnCheckOut.Size = new System.Drawing.Size(100, 45);
      this.btnCheckOut.TabIndex = 3;
      this.btnCheckOut.Text = "Выселить";
      this.btnCheckOut.UseVisualStyleBackColor = true;
      this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);
      // 
      // CheckOutForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(382, 183);
      this.Controls.Add(this.btnCheckOut);
      this.Controls.Add(this.lblInfo);
      this.Controls.Add(this.cbBooking);
      this.Controls.Add(this.label1);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "CheckOutForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "CheckOutForm";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.ComboBox cbBooking;
    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.Button btnCheckOut;
  }
}