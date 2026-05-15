namespace HotelManagement.Forms {
  partial class CheckInForm {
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
      this.cbGuest = new System.Windows.Forms.ComboBox();
      this.label2 = new System.Windows.Forms.Label();
      this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
      this.label3 = new System.Windows.Forms.Label();
      this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
      this.label4 = new System.Windows.Forms.Label();
      this.cbRoom = new System.Windows.Forms.ComboBox();
      this.label5 = new System.Windows.Forms.Label();
      this.cbPaymentMethod = new System.Windows.Forms.ComboBox();
      this.btnCheckIn = new System.Windows.Forms.Button();
      this.lblTotalAmount = new System.Windows.Forms.Label();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(20, 20);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(46, 16);
      this.label1.TabIndex = 0;
      this.label1.Text = "Гость:";
      // 
      // cbGuest
      // 
      this.cbGuest.FormattingEnabled = true;
      this.cbGuest.Location = new System.Drawing.Point(120, 17);
      this.cbGuest.Name = "cbGuest";
      this.cbGuest.Size = new System.Drawing.Size(200, 24);
      this.cbGuest.TabIndex = 1;
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(20, 60);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(51, 16);
      this.label2.TabIndex = 2;
      this.label2.Text = "Заезд:";
      // 
      // dtpCheckIn
      // 
      this.dtpCheckIn.Location = new System.Drawing.Point(120, 57);
      this.dtpCheckIn.Name = "dtpCheckIn";
      this.dtpCheckIn.Size = new System.Drawing.Size(200, 22);
      this.dtpCheckIn.TabIndex = 3;
      this.dtpCheckIn.ValueChanged += new System.EventHandler(this.dtpCheckIn_ValueChanged);
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(20, 100);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(52, 16);
      this.label3.TabIndex = 4;
      this.label3.Text = "Выезд:";
      // 
      // dtpCheckOut
      // 
      this.dtpCheckOut.Location = new System.Drawing.Point(120, 97);
      this.dtpCheckOut.Name = "dtpCheckOut";
      this.dtpCheckOut.Size = new System.Drawing.Size(200, 22);
      this.dtpCheckOut.TabIndex = 5;
      this.dtpCheckOut.ValueChanged += new System.EventHandler(this.dtpCheckOut_ValueChanged);
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point(20, 140);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(53, 16);
      this.label4.TabIndex = 6;
      this.label4.Text = "Номер:";
      // 
      // cbRoom
      // 
      this.cbRoom.FormattingEnabled = true;
      this.cbRoom.Location = new System.Drawing.Point(120, 137);
      this.cbRoom.Name = "cbRoom";
      this.cbRoom.Size = new System.Drawing.Size(200, 24);
      this.cbRoom.TabIndex = 7;
      this.cbRoom.SelectedIndexChanged += new System.EventHandler(this.cbRoom_SelectedIndexChanged);
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point(20, 180);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(109, 16);
      this.label5.TabIndex = 8;
      this.label5.Text = "Способ оплаты:";
      // 
      // cbPaymentMethod
      // 
      this.cbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cbPaymentMethod.FormattingEnabled = true;
      this.cbPaymentMethod.Items.AddRange(new object[] {
            "Наличные",
            "Карта"});
      this.cbPaymentMethod.Location = new System.Drawing.Point(135, 177);
      this.cbPaymentMethod.Name = "cbPaymentMethod";
      this.cbPaymentMethod.Size = new System.Drawing.Size(185, 24);
      this.cbPaymentMethod.TabIndex = 9;
      // 
      // btnCheckIn
      // 
      this.btnCheckIn.Location = new System.Drawing.Point(270, 236);
      this.btnCheckIn.Name = "btnCheckIn";
      this.btnCheckIn.Size = new System.Drawing.Size(100, 45);
      this.btnCheckIn.TabIndex = 10;
      this.btnCheckIn.Text = "Заселить";
      this.btnCheckIn.UseVisualStyleBackColor = true;
      this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
      // 
      // lblTotalAmount
      // 
      this.lblTotalAmount.AutoSize = true;
      this.lblTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.lblTotalAmount.Location = new System.Drawing.Point(20, 220);
      this.lblTotalAmount.Name = "lblTotalAmount";
      this.lblTotalAmount.Size = new System.Drawing.Size(102, 16);
      this.lblTotalAmount.TabIndex = 11;
      this.lblTotalAmount.Text = "Итого: 0 руб.";
      // 
      // CheckInForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(382, 293);
      this.Controls.Add(this.lblTotalAmount);
      this.Controls.Add(this.btnCheckIn);
      this.Controls.Add(this.cbPaymentMethod);
      this.Controls.Add(this.label5);
      this.Controls.Add(this.cbRoom);
      this.Controls.Add(this.label4);
      this.Controls.Add(this.dtpCheckOut);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.dtpCheckIn);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.cbGuest);
      this.Controls.Add(this.label1);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "CheckInForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "CheckInForm";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.ComboBox cbGuest;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.DateTimePicker dtpCheckIn;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.DateTimePicker dtpCheckOut;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.ComboBox cbRoom;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.ComboBox cbPaymentMethod;
    private System.Windows.Forms.Button btnCheckIn;
    private System.Windows.Forms.Label lblTotalAmount;
  }
}