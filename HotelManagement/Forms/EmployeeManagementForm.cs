using System;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;
using Microsoft.VisualBasic;

namespace HotelManagement.Forms {
  public partial class EmployeeManagementForm : Form {
    private EmployeeRepository _employeeRepo;
    private BindingSource _bs = new BindingSource();

    public EmployeeManagementForm(EmployeeRepository employeeRepo) {
      InitializeComponent();
      _employeeRepo = employeeRepo;
      LoadEmployees();
    }

    private void LoadEmployees() {
      var employees = _employeeRepo.GetAllEmployees();
      _bs.DataSource = employees;
      dgvEmployees.DataSource = _bs;
      dgvEmployees.Columns["Id"].Visible = false;
    }

    private void btnAdd_Click(object sender, EventArgs e) {
      string name = Interaction.InputBox("Введите ФИО сотрудника:", "Добавление");
      if (string.IsNullOrWhiteSpace(name)) return;
      string position = Interaction.InputBox("Введите должность:", "Добавление");
      _employeeRepo.AddEmployee(new Employee { FullName = name, Position = position });
      LoadEmployees();
    }

    private void btnDelete_Click(object sender, EventArgs e) {
      if (dgvEmployees.CurrentRow == null) return;
      var emp = (Employee)dgvEmployees.CurrentRow.DataBoundItem;
      if (MessageBox.Show($"Удалить {emp.FullName}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes) {
        _employeeRepo.DeleteEmployee(emp.Id);
        LoadEmployees();
      }
    }

    private void btnRefresh_Click(object sender, EventArgs e) {
      LoadEmployees();
    }
  }
}