using System;
using System.Linq;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class CleaningManagementForm : Form {
    private CleaningTaskRepository _cleaningRepo;
    private RoomRepository _roomRepo;
    private EmployeeRepository _employeeRepo;
    private BindingSource _bs = new BindingSource();

    public CleaningManagementForm(CleaningTaskRepository cleaningRepo, RoomRepository roomRepo, EmployeeRepository employeeRepo) {
      InitializeComponent();
      _cleaningRepo = cleaningRepo;
      _roomRepo = roomRepo;
      _employeeRepo = employeeRepo;
      LoadTasks();
      LoadRooms();
      LoadEmployees();
    }

    private void LoadTasks() {
      var tasks = _cleaningRepo.GetAllCleaningTasks();
      _bs.DataSource = tasks;
      dgvTasks.DataSource = _bs;
      dgvTasks.Columns["Id"].Visible = false;
      dgvTasks.Columns["RoomId"].Visible = false;
      dgvTasks.Columns["EmployeeId"].Visible = false;
    }

    private void LoadRooms() {
      var dirtyRooms = _roomRepo.GetAllRooms().Where(r => r.Status == "Грязный").ToList();
      cbRoom.DataSource = dirtyRooms;
      cbRoom.DisplayMember = "Number";
      cbRoom.ValueMember = "Id";
    }

    private void LoadEmployees() {
      var employees = _employeeRepo.GetAllEmployees();
      cbEmployee.DataSource = employees;
      cbEmployee.DisplayMember = "FullName";
      cbEmployee.ValueMember = "Id";
    }

    private void btnAssign_Click(object sender, EventArgs e) {
      if (cbRoom.SelectedItem == null) {
        MessageBox.Show("Выберите номер.");
        return;
      }
      if (cbEmployee.SelectedItem == null) {
        MessageBox.Show("Выберите уборщика.");
        return;
      }
      var room = (Room)cbRoom.SelectedItem;
      var employee = (Employee)cbEmployee.SelectedItem;
      var task = new CleaningTask {
        RoomId = room.Id,
        EmployeeId = employee.Id,
        AssignedDate = DateTime.Now,
        Status = "Назначено"
      };
      _cleaningRepo.AddCleaningTask(task);
      _roomRepo.ChangeRoomStatus(room.Id, "Назначен к уборке");
      LoadTasks();
      LoadRooms();
      MessageBox.Show("Задание на уборку назначено.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnComplete_Click(object sender, EventArgs e) {
      if (dgvTasks.CurrentRow == null) return;
      var task = (CleaningTask)dgvTasks.CurrentRow.DataBoundItem;
      if (task.Status == "Выполнено") {
        MessageBox.Show("Это задание уже выполнено.");
        return;
      }
      _cleaningRepo.CompleteCleaningTask(task.Id);
      _roomRepo.ChangeRoomStatus(task.RoomId, "Чистый");
      LoadTasks();
      LoadRooms();
      MessageBox.Show("Уборка выполнена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnRefresh_Click(object sender, EventArgs e) {
      LoadTasks();
      LoadRooms();
    }
  }
}