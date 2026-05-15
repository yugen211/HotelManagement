using System;
using System.Windows.Forms;
using HotelManagement.Data;

namespace HotelManagement.Forms {
  public partial class UserMainForm : Form {
    private BookingRepository _bookingRepo;
    private RoomRepository _roomRepo;

    public UserMainForm() {
      InitializeComponent();
      _bookingRepo = new BookingRepository();
      _roomRepo = new RoomRepository();
      LoadOccupancy();
    }

    private void LoadOccupancy() {
      // Расчёт процента загрузки за текущий месяц
      DateTime start = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
      DateTime end = start.AddMonths(1).AddDays(-1);
      double occupancy = CalculateOccupancy(start, end);
      lblOccupancy.Text = $"Процент загрузки номерного фонда (текущий месяц): {occupancy:F2}%";
    }

    private double CalculateOccupancy(DateTime start, DateTime end) {
      var rooms = _roomRepo.GetAllRooms();
      if (rooms.Count == 0) return 0;
      var bookings = _bookingRepo.GetAllBookings();
      double soldNights = 0;
      foreach (var b in bookings) {
        if (b.Status == "Отменено") continue;
        DateTime checkIn = b.CheckInDate;
        DateTime checkOut = b.CheckOutDate ?? end;
        if (checkIn > end || checkOut < start) continue;
        DateTime effectiveCheckIn = checkIn < start ? start : checkIn;
        DateTime effectiveCheckOut = checkOut > end ? end : checkOut;
        soldNights += (effectiveCheckOut - effectiveCheckIn).TotalDays;
      }
      double totalRoomNights = rooms.Count * (end - start).TotalDays + 1;
      return (soldNights / totalRoomNights) * 100;
    }

    private void btnRefresh_Click(object sender, EventArgs e) {
      LoadOccupancy();
    }
  }
}