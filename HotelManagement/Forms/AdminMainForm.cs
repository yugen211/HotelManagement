using System;
using System.Windows.Forms;
using HotelManagement.Data;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class AdminMainForm : Form {
    private UserRepository _userRepo;
    private User _currentUser;
    private BookingRepository _bookingRepo;
    private RoomRepository _roomRepo;
    private GuestRepository _guestRepo;
    private PaymentRepository _paymentRepo;
    private EmployeeRepository _employeeRepo;
    private CleaningTaskRepository _cleaningRepo;

    public AdminMainForm(UserRepository userRepo, User currentUser) {
      InitializeComponent();
      _userRepo = userRepo;
      _currentUser = currentUser;
      _bookingRepo = new BookingRepository();
      _roomRepo = new RoomRepository();
      _guestRepo = new GuestRepository();
      _paymentRepo = new PaymentRepository();
      _employeeRepo = new EmployeeRepository();
      _cleaningRepo = new CleaningTaskRepository();
    }

    private void manageUsersToolStripMenuItem_Click(object sender, EventArgs e) {
      var form = new UserManagementForm(_userRepo);
      form.ShowDialog();
    }


    private void manageRoomsToolStripMenuItem_Click(object sender, EventArgs e) {
      var form = new RoomManagementForm(_roomRepo);
      form.ShowDialog();
    }

    private void manageGuestsToolStripMenuItem_Click(object sender, EventArgs e) {
      var form = new GuestManagementForm(_guestRepo);
      form.ShowDialog();
    }

    private void manageBookingsToolStripMenuItem_Click(object sender, EventArgs e) {
      var form = new BookingManagementForm(_bookingRepo, _guestRepo, _roomRepo);
      form.ShowDialog();
    }

    private void checkInToolStripMenuItem_Click(object sender, EventArgs e) {
      var form = new CheckInForm(_guestRepo, _roomRepo, _bookingRepo, _paymentRepo);
      form.ShowDialog();
    }

    private void checkOutToolStripMenuItem_Click(object sender, EventArgs e) {
      var form = new CheckOutForm(_bookingRepo, _roomRepo, _guestRepo);
      form.ShowDialog();
    }

    private void manageCleaningToolStripMenuItem_Click(object sender, EventArgs e) {
      var form = new CleaningManagementForm(_cleaningRepo, _roomRepo, _employeeRepo);
      form.ShowDialog();
    }

    private void manageEmployeesToolStripMenuItem_Click(object sender, EventArgs e) {
      var form = new EmployeeManagementForm(_employeeRepo);
      form.ShowDialog();
    }

    private void financialReportsToolStripMenuItem_Click(object sender, EventArgs e) {
      var form = new ReportForm(_bookingRepo, _paymentRepo, _roomRepo);
      form.ShowDialog();
    }
  }
}