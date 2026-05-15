using System;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class BookingManagementForm : Form {
    private BookingRepository _bookingRepo;
    private GuestRepository _guestRepo;
    private RoomRepository _roomRepo;
    private BindingSource _bs = new BindingSource();

    public BookingManagementForm(BookingRepository bookingRepo, GuestRepository guestRepo, RoomRepository roomRepo) {
      InitializeComponent();
      _bookingRepo = bookingRepo;
      _guestRepo = guestRepo;
      _roomRepo = roomRepo;
      LoadBookings();
    }

    private void LoadBookings() {
      var bookings = _bookingRepo.GetAllBookings();
      _bs.DataSource = bookings;
      dgvBookings.DataSource = _bs;
      dgvBookings.Columns["Id"].Visible = false;
      dgvBookings.Columns["GuestId"].Visible = false;
      dgvBookings.Columns["RoomId"].Visible = false;
    }

    private void btnAdd_Click(object sender, EventArgs e) {
      var form = new BookingEditForm(_guestRepo, _roomRepo);
      if (form.ShowDialog() == DialogResult.OK) {
        _bookingRepo.AddBooking(form.Booking);
        LoadBookings();
      }
    }

    private void btnCancel_Click(object sender, EventArgs e) {
      if (dgvBookings.CurrentRow == null) return;
      var booking = (Booking)dgvBookings.CurrentRow.DataBoundItem;
      if (booking.Status == "Отменено") {
        MessageBox.Show("Бронирование уже отменено.");
        return;
      }
      if (MessageBox.Show($"Отменить бронирование?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes) {
        _bookingRepo.CancelBooking(booking.Id);
        LoadBookings();
      }
    }

    private void btnRefresh_Click(object sender, EventArgs e) {
      LoadBookings();
    }
  }
}