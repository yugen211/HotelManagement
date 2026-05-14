using System;
using System.Windows.Forms;
using HotelManagement.Models;
using Microsoft.VisualBasic;

namespace HotelManagement.Forms {
  public partial class AdminMainForm : Form {
    private DbManager _db;
    private User _currentUser;
    private BindingSource _usersBinding = new BindingSource();

    public AdminMainForm(DbManager db, User currentUser) {
      InitializeComponent();
      _db = db;
      _currentUser = currentUser;
      LoadUsers();
      LoadOccupancy();
    }

    private void LoadUsers() {
      var users = _db.GetAllUsers();
      _usersBinding.DataSource = users;
      dgvUsers.DataSource = _usersBinding;
      dgvUsers.Columns["Password"].Visible = false;
    }

    private void LoadOccupancy() {
      double percent = _db.GetOccupancyPercent();
      lblOccupancy.Text = $"Процент загрузки номерного фонда (текущий месяц): {percent:F2}%";
    }

    private void btnAddUser_Click(object sender, EventArgs e) {
      string username = Interaction.InputBox("Введите логин нового пользователя:", "Добавление");
      if (string.IsNullOrWhiteSpace(username)) return;
      string role = MessageBox.Show("Назначить роль Администратора?", "Роль", MessageBoxButtons.YesNo) == DialogResult.Yes ? "Admin" : "User";
      try {
        _db.AddUser(username, "temp123", role);
        LoadUsers();
        MessageBox.Show("Пользователь добавлен. Временный пароль: temp123", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
      }
      catch (Exception ex) {
        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    private void btnUnblock_Click(object sender, EventArgs e) {
      if (dgvUsers.CurrentRow == null) return;
      var user = (User)dgvUsers.CurrentRow.DataBoundItem;
      if (user.Role == "Admin" && user.Username == _currentUser.Username) {
        MessageBox.Show("Нельзя разблокировать самого себя через эту кнопку.");
        return;
      }
      user.IsBlocked = false;
      user.FailedAttempts = 0;
      _db.UpdateUser(user);
      LoadUsers();
      MessageBox.Show("Пользователь разблокирован.");
    }

    private void btnEditUser_Click(object sender, EventArgs e) {
      if (dgvUsers.CurrentRow == null) return;
      var user = (User)dgvUsers.CurrentRow.DataBoundItem;
      var editForm = new EditUserForm(user, _db);
      if (editForm.ShowDialog() == DialogResult.OK)
        LoadUsers();
    }

    private void btnRefreshOccupancy_Click(object sender, EventArgs e) {
      double percent = _db.GetOccupancyPercent();
      lblOccupancy.Text = $"Процент загрузки номерного фонда (текущий месяц): {percent:F2}%";
    }
  }
}