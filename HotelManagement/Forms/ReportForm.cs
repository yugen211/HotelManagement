using System;
using System.Linq;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class ReportForm : Form {
    private BookingRepository _bookingRepo;
    private PaymentRepository _paymentRepo;
    private RoomRepository _roomRepo;

    public ReportForm(BookingRepository bookingRepo, PaymentRepository paymentRepo, RoomRepository roomRepo) {
      InitializeComponent();
      _bookingRepo = bookingRepo;
      _paymentRepo = paymentRepo;
      _roomRepo = roomRepo;
      dtpStart.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
      dtpEnd.Value = dtpStart.Value.AddMonths(1).AddDays(-1);
    }

    private void btnCalculate_Click(object sender, EventArgs e) {
      DateTime start = dtpStart.Value.Date;
      DateTime end = dtpEnd.Value.Date;
      if (start > end) {
        MessageBox.Show("Начало периода не может быть позже конца.");
        return;
      }

      var rooms = _roomRepo.GetAllRooms();
      if (rooms.Count == 0) {
        txtResult.Text = "Нет номеров в базе.";
        return;
      }

      var bookings = _bookingRepo.GetAllBookings()
          .Where(b => b.Status != "Отменено" && b.CheckInDate <= end && (b.CheckOutDate ?? end) >= start)
          .ToList();

      double soldNights = 0;
      double totalRevenue = 0;

      foreach (var b in bookings) {
        DateTime checkIn = b.CheckInDate;
        DateTime checkOut = b.CheckOutDate ?? end;
        if (checkIn > end || checkOut < start) continue;
        DateTime effectiveCheckIn = checkIn < start ? start : checkIn;
        DateTime effectiveCheckOut = checkOut > end ? end : checkOut;
        double nights = (effectiveCheckOut - effectiveCheckIn).TotalDays;
        soldNights += nights;

        // Выручка: либо из TotalAmount, либо пересчёт по цене номера
        if (b.TotalAmount > 0)
          totalRevenue += b.TotalAmount;
        else if (b.RoomId.HasValue) {
          var room = rooms.FirstOrDefault(r => r.Id == b.RoomId);
          if (room != null)
            totalRevenue += room.PricePerNight * nights;
        }
      }

      double totalRoomNights = rooms.Count * (end - start).TotalDays + 1;
      double occupancy = (soldNights / totalRoomNights) * 100;
      double adr = soldNights > 0 ? totalRevenue / soldNights : 0;
      double revpar = totalRevenue / rooms.Count;

      txtResult.Text = $"Период: {start:dd.MM.yyyy} - {end:dd.MM.yyyy}\r\n" +
                       $"=================================\r\n" +
                       $"Процент загрузки: {occupancy:F2}%\r\n" +
                       $"ADR (средний доход за проданный номер): {adr:F2} руб.\r\n" +
                       $"RevPAR (доход на номер в отеле): {revpar:F2} руб.\r\n" +
                       $"=================================\r\n" +
                       $"Общая выручка: {totalRevenue:F2} руб.\r\n" +
                       $"Продано ночей: {soldNights:F0}";
    }
  }
}