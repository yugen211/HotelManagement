using System;
using System.Windows.Forms;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class EditUserForm : Form {
    private User _user;
    private DbManager _db;
    public EditUserForm(User user, DbManager db) {
      InitializeComponent();
      _user = user;
      _db = db;
      txtUsername.Text = user.Username;
      cbRole.SelectedItem = user.Role;
      chkBlocked.Checked = user.IsBlocked;
    }

    private void btnSave_Click(object sender, EventArgs e) {
      _user.Role = cbRole.SelectedItem.ToString();
      _user.IsBlocked = chkBlocked.Checked;
      if (chkResetPassword.Checked) {
        _user.Password = "temp123";
        _user.FirstLogin = true;
      }
      _db.UpdateUser(_user);
      DialogResult = DialogResult.OK;
      Close();
    }

    private void btnCancel_Click(object sender, EventArgs e) {
      this.DialogResult = DialogResult.Cancel;
      this.Close();
    }
  }
}