using System;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class EditUserForm : Form {
    private User _user;
    private UserRepository _userRepo;

    public EditUserForm(User user, UserRepository userRepo) {
      InitializeComponent();
      _user = user;
      _userRepo = userRepo;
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
      _userRepo.UpdateUser(_user);
      DialogResult = DialogResult.OK;
      Close();
    }
  }
}