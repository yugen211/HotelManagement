using System;
using System.Linq;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class CheckInForm : Form {
    private GuestRepository _guestRepo;
    private RoomRepository _roomRepo;
    private BookingRepository _bookingRepo;
    private PaymentRepository _paymentRepo;
    private Booking _currentBooking;

    public CheckInForm(GuestRepository guestRepo, RoomRepository roomRepo, BookingRepository bookingRepo, PaymentRepository paymentRepo) {
      InitializeComponent();
      _guestRepo = guestRepo;
      _roomRepo = roomRepo;
      _bookingRepo = bookingRepo;
      _paymentRepo = paymentRepo;
      LoadGuests();
      LoadAvailableRooms();
      cbPaymentMethod.SelectedIndex = 0;
    }

    private void LoadGuests() {
      var guests = _guestRepo.GetAllGuests();
      cbGuest.DataSource = guests;
      cbGuest.DisplayMember = "FullName";
      cbGuest.ValueMember = "Id";
    }

    private void LoadAvailableRooms() {
      string checkIn = dtpCheckIn.Value.ToString("yyyy-MM-dd");
      string checkOut = dtpCheckOut.Value.ToString("yyyy-MM-dd");
      var available = _roomRepo.GetAvailableRooms(checkIn, checkOut);
      cbRoom.DataSource = available;
      cbRoom.DisplayMember = "Number";
      cbRoom.ValueMember = "Id";
      if (cbRoom.Items.Count > 0)
        UpdateTotal();
    }

    private void UpdateTotal() {
      if (cbRoom.SelectedItem != null && dtpCheckOut.Value > dtpCheckIn.Value) {
        var room = (Room)cbRoom.SelectedItem;
        int nights = (dtpCheckOut.Value - dtpCheckIn.Value).Days;
        double total = room.PricePerNight * nights;
        lblTotalAmount.Text = $"Итого: {total:F2} руб.";
      }
      else
        lblTotalAmount.Text = "Итого: 0 руб.";
    }

    private void dtpCheckIn_ValueChanged(object sender, EventArgs e) { LoadAvailableRooms(); UpdateTotal(); }
    private void dtpCheckOut_ValueChanged(object sender, EventArgs e) { LoadAvailableRooms(); UpdateTotal(); }
    private void cbRoom_SelectedIndexChanged(object sender, EventArgs e) { UpdateTotal(); }

    private void btnCheckIn_Click(object sender, EventArgs e) {
      if (cbRoom.SelectedItem == null) {
        MessageBox.Show("Выберите номер.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }
      if (cbGuest.SelectedItem == null) {
        MessageBox.Show("Выберите гостя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }
      if (dtpCheckOut.Value <= dtpCheckIn.Value) {
        MessageBox.Show("Дата выезда должна быть позже даты заезда.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }

      var room = (Room)cbRoom.SelectedItem;
      int nights = (dtpCheckOut.Value - dtpCheckIn.Value).Days;
      double total = room.PricePerNight * nights;

      var booking = new Booking {
        GuestId = (int)cbGuest.SelectedValue,
        RoomId = room.Id,
        CheckInDate = dtpCheckIn.Value,
        CheckOutDate = dtpCheckOut.Value,
        Status = "Заселен",
        TotalAmount = total
      };
      _bookingRepo.AddBooking(booking);
      // Получаем последнее добавленное бронирование (упрощённо)
      var allBookings = _bookingRepo.GetAllBookings();
      var lastBooking = allBookings.LastOrDefault();
      if (lastBooking != null) {
        var payment = new Payment {
          BookingId = lastBooking.Id,
          Amount = total,
          PaymentDate = DateTime.Now,
          PaymentMethod = cbPaymentMethod.SelectedItem.ToString()
        };
        _paymentRepo.AddPayment(payment);
      }
      _roomRepo.ChangeRoomStatus(room.Id, "Занят");

      MessageBox.Show("Заселение выполнено успешно.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
      DialogResult = DialogResult.OK;
      Close();
    }
  }
}