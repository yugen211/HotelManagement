using System;
using System.Windows.Forms;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class GuestEditForm : Form {
    public Guest Guest { get; private set; }

    public GuestEditForm(Guest guest = null) {
      InitializeComponent();
      if (guest != null) {
        Guest = guest;
        txtFullName.Text = guest.FullName;
        txtPhone.Text = guest.Phone;
        txtPassport.Text = guest.Passport;
      }
      else {
        Guest = new Guest();
      }
    }

    private void btnSave_Click(object sender, EventArgs e) {
      if (string.IsNullOrWhiteSpace(txtFullName.Text)) {
        MessageBox.Show("Введите ФИО гостя.");
        return;
      }
      Guest.FullName = txtFullName.Text.Trim();
      Guest.Phone = txtPhone.Text.Trim();
      Guest.Passport = txtPassport.Text.Trim();
      DialogResult = DialogResult.OK;
      Close();
    }
  }
}