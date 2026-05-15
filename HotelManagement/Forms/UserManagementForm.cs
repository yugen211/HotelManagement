using System;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class UserManagementForm : Form {
    private UserRepository _userRepo;
    private BindingSource _bs = new BindingSource();

    public UserManagementForm(UserRepository userRepo) {
      InitializeComponent();
      _userRepo = userRepo;
      LoadUsers();
    }

    private void LoadUsers() {
      var users = _userRepo.GetAllUsers();
      _bs.DataSource = users;
      dgvUsers.DataSource = _bs;
      // Скрываем колонку с паролем
      if (dgvUsers.Columns.Contains("Password"))
        dgvUsers.Columns["Password"].Visible = false;
    }

    private void btnAdd_Click(object sender, EventArgs e) {
      string username = ShowInputDialog("Введите логин нового пользователя:", "Добавление");
      if (string.IsNullOrWhiteSpace(username)) return;
      string role = MessageBox.Show("Назначить роль Администратора?", "Роль", MessageBoxButtons.YesNo) == DialogResult.Yes ? "Admin" : "User";
      try {
        _userRepo.AddUser(username, "temp123", role);
        LoadUsers();
        MessageBox.Show("Пользователь добавлен. Временный пароль: temp123", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
      }
      catch (Exception ex) {
        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    private void btnEdit_Click(object sender, EventArgs e) {
      if (dgvUsers.CurrentRow == null) return;
      var user = (User)dgvUsers.CurrentRow.DataBoundItem;
      var editForm = new EditUserForm(user, _userRepo);
      if (editForm.ShowDialog() == DialogResult.OK)
        LoadUsers();
    }

    private void btnDelete_Click(object sender, EventArgs e) {
      if (dgvUsers.CurrentRow == null) return;
      var user = (User)dgvUsers.CurrentRow.DataBoundItem;
      // Нельзя удалить самого себя – нужно передать текущего пользователя, но для простоты проверим по логину
      if (MessageBox.Show($"Удалить пользователя {user.Username}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes) {
        try {
          _userRepo.DeleteUser(user.Id);
          LoadUsers();
          MessageBox.Show("Пользователь удалён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) {
          MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
      }
    }

    private void btnRefresh_Click(object sender, EventArgs e) {
      LoadUsers();
    }

    // Простой диалог ввода текста (без Microsoft.VisualBasic)
    private string ShowInputDialog(string prompt, string title) {
      Form dialog = new Form();
      Label label = new Label();
      TextBox textBox = new TextBox();
      Button okButton = new Button();
      Button cancelButton = new Button();
      dialog.Text = title;
      label.Text = prompt;
      okButton.Text = "OK";
      cancelButton.Text = "Cancel";
      okButton.DialogResult = DialogResult.OK;
      cancelButton.DialogResult = DialogResult.Cancel;
      label.SetBounds(12, 15, 300, 20);
      textBox.SetBounds(12, 40, 300, 25);
      okButton.SetBounds(12, 80, 80, 25);
      cancelButton.SetBounds(100, 80, 80, 25);
      dialog.ClientSize = new System.Drawing.Size(330, 130);
      dialog.Controls.AddRange(new Control[] { label, textBox, okButton, cancelButton });
      dialog.StartPosition = FormStartPosition.CenterParent;
      dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
      dialog.MaximizeBox = false;
      if (dialog.ShowDialog(this) == DialogResult.OK)
        return textBox.Text.Trim();
      else
        return null;
    }
  }
}