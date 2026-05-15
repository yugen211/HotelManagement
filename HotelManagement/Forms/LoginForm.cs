using System;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;
using HotelManagement.Forms;

namespace HotelManagement {
  public partial class LoginForm : Form {
    private UserRepository _userRepo;

    public LoginForm() {
      InitializeComponent();
      _userRepo = new UserRepository();
    }

    private void btnLogin_Click(object sender, EventArgs e) {
      string username = txtUsername.Text.Trim();
      string password = txtPassword.Text;

      var user = _userRepo.GetUserByUsername(username);
      if (user == null) {
        MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }

      if (user.IsBlocked || (user.LastLoginDate.HasValue && user.LastLoginDate.Value.AddMonths(1) < DateTime.Now)) {
        MessageBox.Show("Вы заблокированы. Обратитесь к администратору.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      if (user.Password != password) {
        user.FailedAttempts++;
        if (user.FailedAttempts >= 3) {
          user.IsBlocked = true;
          MessageBox.Show("Превышено количество попыток. Учётная запись заблокирована.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        _userRepo.UpdateUser(user);
        MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }

      user.FailedAttempts = 0;
      user.LastLoginDate = DateTime.Now;
      _userRepo.UpdateUser(user);
      MessageBox.Show("Вы успешно авторизовались.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

      if (user.FirstLogin) {
        var changeForm = new ChangePasswordForm(user, _userRepo);
        changeForm.ShowDialog();
        if (changeForm.PasswordChanged)
          OpenMainForm(user);
        else
          Application.Exit();
      }
      else {
        OpenMainForm(user);
      }
    }

    private void OpenMainForm(User user) {
      Form mainForm;
      if (user.Role == "Admin")
        mainForm = new AdminMainForm(_userRepo, user);
      else
        mainForm = new UserMainForm();
      mainForm.FormClosed += (s, args) => Application.Exit();
      mainForm.Show();
      this.Hide();
    }
  }
}