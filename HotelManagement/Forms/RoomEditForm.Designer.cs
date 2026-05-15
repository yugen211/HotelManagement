namespace HotelManagement.Forms {
  partial class RoomEditForm {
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
      this.lblFloor = new System.Windows.Forms.Label();
      this.numFloor = new System.Windows.Forms.NumericUpDown();
      this.lblNumber = new System.Windows.Forms.Label();
      this.txtNumber = new System.Windows.Forms.TextBox();
      this.lblCategory = new System.Windows.Forms.Label();
      this.txtCategory = new System.Windows.Forms.TextBox();
      this.lblPrice = new System.Windows.Forms.Label();
      this.txtPrice = new System.Windows.Forms.TextBox();
      this.lblStatus = new System.Windows.Forms.Label();
      this.cbStatus = new System.Windows.Forms.ComboBox();
      this.btnCancel = new System.Windows.Forms.Button();
      this.btnSave = new System.Windows.Forms.Button();
      ((System.ComponentModel.ISupportInitialize)(this.numFloor)).BeginInit();
      this.SuspendLayout();
      // 
      // lblFloor
      // 
      this.lblFloor.AutoSize = true;
      this.lblFloor.Location = new System.Drawing.Point(20, 20);
      this.lblFloor.Name = "lblFloor";
      this.lblFloor.Size = new System.Drawing.Size(44, 16);
      this.lblFloor.TabIndex = 0;
      this.lblFloor.Text = "Этаж:";
      // 
      // numFloor
      // 
      this.numFloor.Location = new System.Drawing.Point(100, 17);
      this.numFloor.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
      this.numFloor.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
      this.numFloor.Name = "numFloor";
      this.numFloor.Size = new System.Drawing.Size(150, 22);
      this.numFloor.TabIndex = 1;
      this.numFloor.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
      // 
      // lblNumber
      // 
      this.lblNumber.AutoSize = true;
      this.lblNumber.Location = new System.Drawing.Point(20, 60);
      this.lblNumber.Name = "lblNumber";
      this.lblNumber.Size = new System.Drawing.Size(53, 16);
      this.lblNumber.TabIndex = 2;
      this.lblNumber.Text = "Номер:";
      // 
      // txtNumber
      // 
      this.txtNumber.Location = new System.Drawing.Point(100, 57);
      this.txtNumber.Name = "txtNumber";
      this.txtNumber.Size = new System.Drawing.Size(150, 22);
      this.txtNumber.TabIndex = 3;
      // 
      // lblCategory
      // 
      this.lblCategory.AutoSize = true;
      this.lblCategory.Location = new System.Drawing.Point(20, 100);
      this.lblCategory.Name = "lblCategory";
      this.lblCategory.Size = new System.Drawing.Size(78, 16);
      this.lblCategory.TabIndex = 4;
      this.lblCategory.Text = "Категория:";
      // 
      // txtCategory
      // 
      this.txtCategory.Location = new System.Drawing.Point(100, 97);
      this.txtCategory.Name = "txtCategory";
      this.txtCategory.Size = new System.Drawing.Size(150, 22);
      this.txtCategory.TabIndex = 5;
      // 
      // lblPrice
      // 
      this.lblPrice.AutoSize = true;
      this.lblPrice.Location = new System.Drawing.Point(20, 140);
      this.lblPrice.Name = "lblPrice";
      this.lblPrice.Size = new System.Drawing.Size(96, 16);
      this.lblPrice.TabIndex = 6;
      this.lblPrice.Text = "Цена за ночь:";
      // 
      // txtPrice
      // 
      this.txtPrice.Location = new System.Drawing.Point(120, 137);
      this.txtPrice.Name = "txtPrice";
      this.txtPrice.Size = new System.Drawing.Size(130, 22);
      this.txtPrice.TabIndex = 7;
      // 
      // lblStatus
      // 
      this.lblStatus.AutoSize = true;
      this.lblStatus.Location = new System.Drawing.Point(20, 180);
      this.lblStatus.Name = "lblStatus";
      this.lblStatus.Size = new System.Drawing.Size(56, 16);
      this.lblStatus.TabIndex = 8;
      this.lblStatus.Text = "Статус:";
      // 
      // cbStatus
      // 
      this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cbStatus.FormattingEnabled = true;
      this.cbStatus.Items.AddRange(new object[] {
            "Чистый",
            "Занят",
            "Грязный",
            "Назначен к уборке"});
      this.cbStatus.Location = new System.Drawing.Point(100, 177);
      this.cbStatus.Name = "cbStatus";
      this.cbStatus.Size = new System.Drawing.Size(150, 24);
      this.cbStatus.TabIndex = 9;
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(190, 220);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(100, 45);
      this.btnCancel.TabIndex = 10;
      this.btnCancel.Text = "Отмена";
      this.btnCancel.UseVisualStyleBackColor = true;
      // 
      // btnSave
      // 
      this.btnSave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnSave.Location = new System.Drawing.Point(23, 220);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new System.Drawing.Size(100, 45);
      this.btnSave.TabIndex = 11;
      this.btnSave.Text = "Сохранить";
      this.btnSave.UseVisualStyleBackColor = true;
      this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
      // 
      // RoomEditForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(302, 273);
      this.Controls.Add(this.btnSave);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.cbStatus);
      this.Controls.Add(this.lblStatus);
      this.Controls.Add(this.txtPrice);
      this.Controls.Add(this.lblPrice);
      this.Controls.Add(this.txtCategory);
      this.Controls.Add(this.lblCategory);
      this.Controls.Add(this.txtNumber);
      this.Controls.Add(this.lblNumber);
      this.Controls.Add(this.numFloor);
      this.Controls.Add(this.lblFloor);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "RoomEditForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "RoomEditForm";
      ((System.ComponentModel.ISupportInitialize)(this.numFloor)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label lblFloor;
    private System.Windows.Forms.NumericUpDown numFloor;
    private System.Windows.Forms.Label lblNumber;
    private System.Windows.Forms.TextBox txtNumber;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.TextBox txtCategory;
    private System.Windows.Forms.Label lblPrice;
    private System.Windows.Forms.TextBox txtPrice;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.ComboBox cbStatus;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnSave;
  }
}