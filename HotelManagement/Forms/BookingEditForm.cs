using System;
using System.Linq;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class BookingEditForm : Form {
    public Booking Booking { get; private set; }
    private GuestRepository _guestRepo;
    private RoomRepository _roomRepo;

    public BookingEditForm(GuestRepository guestRepo, RoomRepository roomRepo, Booking booking = null) {
      InitializeComponent();
      _guestRepo = guestRepo;
      _roomRepo = roomRepo;
      LoadGuests();
      LoadRooms();

      if (booking != null) {
        Booking = booking;
        cbGuest.SelectedValue = booking.GuestId;
        dtpCheckIn.Value = booking.CheckInDate;
        dtpCheckOut.Value = booking.CheckOutDate ?? booking.CheckInDate.AddDays(1);
        cbRoom.SelectedValue = booking.RoomId ?? 0;
        tbStatus.Text = booking.Status;
        tbTotalAmount.Text = booking.TotalAmount.ToString();
      }
      else {
        Booking = new Booking { Status = "Новое", TotalAmount = 0 };
        dtpCheckOut.Value = dtpCheckIn.Value.AddDays(1);
        tbStatus.Text = "Новое";
      }
      UpdateTotal();
    }

    private void LoadGuests() {
      var guests = _guestRepo.GetAllGuests();
      cbGuest.DataSource = guests;
      cbGuest.DisplayMember = "FullName";
      cbGuest.ValueMember = "Id";
    }

    private void LoadRooms() {
      var rooms = _roomRepo.GetAllRooms();
      cbRoom.DataSource = rooms;
      cbRoom.DisplayMember = "Number";
      cbRoom.ValueMember = "Id";
    }

    private void UpdateTotal() {
      if (cbRoom.SelectedItem != null && dtpCheckOut.Value > dtpCheckIn.Value) {
        var room = (Room)cbRoom.SelectedItem;
        int nights = (dtpCheckOut.Value - dtpCheckIn.Value).Days;
        double total = room.PricePerNight * nights;
        tbTotalAmount.Text = total.ToString("F2");
        Booking.TotalAmount = total;
      }
    }

    private void dtpCheckIn_ValueChanged(object sender, EventArgs e) => UpdateTotal();
    private void dtpCheckOut_ValueChanged(object sender, EventArgs e) => UpdateTotal();
    private void cbRoom_SelectedIndexChanged(object sender, EventArgs e) => UpdateTotal();

    private void btnSave_Click(object sender, EventArgs e) {
      if (cbGuest.SelectedItem == null) {
        MessageBox.Show("Выберите гостя.");
        return;
      }
      if (cbRoom.SelectedItem == null) {
        MessageBox.Show("Выберите номер.");
        return;
      }
      if (dtpCheckOut.Value <= dtpCheckIn.Value) {
        MessageBox.Show("Дата выезда должна быть позже даты заезда.");
        return;
      }

      Booking.GuestId = (int)cbGuest.SelectedValue;
      Booking.RoomId = (int)cbRoom.SelectedValue;
      Booking.CheckInDate = dtpCheckIn.Value;
      Booking.CheckOutDate = dtpCheckOut.Value;
      Booking.Status = tbStatus.Text.Trim();
      UpdateTotal();

      DialogResult = DialogResult.OK;
      Close();
    }
  }
}