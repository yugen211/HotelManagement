using System;
using System.Windows.Forms;

namespace HotelManagement.Forms {
  public partial class UserMainForm : Form {
    private DbManager _db;
    public UserMainForm(DbManager db) {
      InitializeComponent();
      _db = db;
      LoadOccupancy();
    }

    private void LoadOccupancy() {
      double percent = _db.GetOccupancyPercent();
      lblOccupancy.Text = $"Процент загрузки номерного фонда: {percent:F2}%";
    }
  }
}