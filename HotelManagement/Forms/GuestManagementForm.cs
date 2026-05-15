using System;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class GuestManagementForm : Form {
    private GuestRepository _guestRepo;
    private BindingSource _bs = new BindingSource();

    public GuestManagementForm(GuestRepository guestRepo) {
      InitializeComponent();
      _guestRepo = guestRepo;
      LoadGuests();
    }

    private void LoadGuests() {
      var guests = _guestRepo.GetAllGuests();
      _bs.DataSource = guests;
      dgvGuests.DataSource = _bs;
      dgvGuests.Columns["Id"].Visible = false;
    }

    private void btnAdd_Click(object sender, EventArgs e) {
      var form = new GuestEditForm();
      if (form.ShowDialog() == DialogResult.OK) {
        _guestRepo.AddGuest(form.Guest);
        LoadGuests();
      }
    }

    private void btnEdit_Click(object sender, EventArgs e) {
      if (dgvGuests.CurrentRow == null) return;
      var guest = (Guest)dgvGuests.CurrentRow.DataBoundItem;
      var form = new GuestEditForm(guest);
      if (form.ShowDialog() == DialogResult.OK) {
        _guestRepo.UpdateGuest(form.Guest);
        LoadGuests();
      }
    }

    private void btnDelete_Click(object sender, EventArgs e) {
      if (dgvGuests.CurrentRow == null) return;
      var guest = (Guest)dgvGuests.CurrentRow.DataBoundItem;
      if (MessageBox.Show($"Удалить гостя {guest.FullName}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes) {
        _guestRepo.DeleteGuest(guest.Id);
        LoadGuests();
      }
    }

    private void btnRefresh_Click(object sender, EventArgs e) {
      LoadGuests();
    }
  }
}