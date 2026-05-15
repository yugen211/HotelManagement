using System;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class RoomManagementForm : Form {
    private RoomRepository _roomRepo;
    private BindingSource _bs = new BindingSource();

    public RoomManagementForm(RoomRepository roomRepo) {
      InitializeComponent();
      _roomRepo = roomRepo;
      LoadRooms();
    }

    private void LoadRooms() {
      var rooms = _roomRepo.GetAllRooms();
      _bs.DataSource = rooms;
      dgvRooms.DataSource = _bs;
      dgvRooms.Columns["Id"].Visible = false;
    }

    private void btnAdd_Click(object sender, EventArgs e) {
      var form = new RoomEditForm();
      if (form.ShowDialog() == DialogResult.OK) {
        _roomRepo.AddRoom(form.Room);
        LoadRooms();
      }
    }

    private void btnEdit_Click(object sender, EventArgs e) {
      if (dgvRooms.CurrentRow == null) return;
      var room = (Room)dgvRooms.CurrentRow.DataBoundItem;
      var form = new RoomEditForm(room);
      if (form.ShowDialog() == DialogResult.OK) {
        _roomRepo.UpdateRoom(form.Room);
        LoadRooms();
      }
    }

    private void btnDelete_Click(object sender, EventArgs e) {
      if (dgvRooms.CurrentRow == null) return;
      var room = (Room)dgvRooms.CurrentRow.DataBoundItem;
      if (MessageBox.Show($"Удалить номер {room.Number}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes) {
        _roomRepo.DeleteRoom(room.Id);
        LoadRooms();
      }
    }

    private void btnRefresh_Click(object sender, EventArgs e) {
      LoadRooms();
    }
  }
}