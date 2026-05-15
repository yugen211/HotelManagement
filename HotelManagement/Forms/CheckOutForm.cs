using System;
using System.Linq;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class CheckOutForm : Form {
    private BookingRepository _bookingRepo;
    private RoomRepository _roomRepo;
    private GuestRepository _guestRepo;

    public CheckOutForm(BookingRepository bookingRepo, RoomRepository roomRepo, GuestRepository guestRepo) {
      InitializeComponent();
      _bookingRepo = bookingRepo;
      _roomRepo = roomRepo;
      _guestRepo = guestRepo;
      LoadActiveBookings();
    }

    private void LoadActiveBookings() {
      var bookings = _bookingRepo.GetAllBookings()
          .Where(b => b.Status == "Заселен" && b.RoomId.HasValue)
          .ToList();
      cbBooking.DataSource = bookings;
      cbBooking.DisplayMember = "Id";
      cbBooking.ValueMember = "Id";
    }

    private void cbBooking_SelectedIndexChanged(object sender, EventArgs e) {
      if (cbBooking.SelectedItem == null) return;
      var booking = (Booking)cbBooking.SelectedItem;
      var room = _roomRepo.GetAllRooms().FirstOrDefault(r => r.Id == booking.RoomId);
      var guest = _guestRepo.GetAllGuests().FirstOrDefault(g => g.Id == booking.GuestId);
      lblInfo.Text = $"Гость: {guest?.FullName}\nНомер: {room?.Number}\nЗаезд: {booking.CheckInDate:dd.MM.yyyy}\nВыезд: {booking.CheckOutDate?.ToString("dd.MM.yyyy") ?? "не указан"}";
    }

    private void btnCheckOut_Click(object sender, EventArgs e) {
      if (cbBooking.SelectedItem == null) return;
      var booking = (Booking)cbBooking.SelectedItem;
      booking.Status = "Завершено";
      booking.CheckOutDate = DateTime.Now;
      _bookingRepo.UpdateBooking(booking);
      if (booking.RoomId.HasValue)
        _roomRepo.ChangeRoomStatus(booking.RoomId.Value, "Грязный");
      MessageBox.Show("Выселение оформлено.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
      LoadActiveBookings();
      lblInfo.Text = "";
    }
  }
}