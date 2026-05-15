using System;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class ChangePasswordForm : Form {
    private User _user;
    private UserRepository _userRepo;
    public bool PasswordChanged { get; private set; }

    public ChangePasswordForm(User user, UserRepository userRepo) {
      InitializeComponent();
      _user = user;
      _userRepo = userRepo;
      PasswordChanged = false;
    }

    private void btnChange_Click(object sender, EventArgs e) {
      if (_user.Password != txtOldPassword.Text) {
        MessageBox.Show("Неверный текущий пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }
      if (string.IsNullOrWhiteSpace(txtNewPassword.Text)) {
        MessageBox.Show("Новый пароль не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }
      if (txtNewPassword.Text != txtConfirmPassword.Text) {
        MessageBox.Show("Новый пароль и подтверждение не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }

      _user.Password = txtNewPassword.Text;
      _user.FirstLogin = false;
      _userRepo.UpdateUser(_user);
      PasswordChanged = true;
      MessageBox.Show("Пароль успешно изменён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
      Close();
    }
  }
}