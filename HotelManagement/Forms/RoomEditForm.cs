using System;
using System.Windows.Forms;
using HotelManagement.Models;

namespace HotelManagement.Forms {
  public partial class RoomEditForm : Form {
    public Room Room { get; private set; }

    public RoomEditForm(Room room = null) {
      InitializeComponent();
      if (room != null) {
        Room = room;
        numFloor.Value = room.Floor;
        txtNumber.Text = room.Number;
        txtCategory.Text = room.Category;
        txtPrice.Text = room.PricePerNight.ToString();
        cbStatus.SelectedItem = room.Status;
      }
      else {
        Room = new Room { Status = "Чистый" };
        cbStatus.SelectedItem = "Чистый";
      }
    }

    private void btnSave_Click(object sender, EventArgs e) {
      if (string.IsNullOrWhiteSpace(txtNumber.Text)) {
        MessageBox.Show("Введите номер.");
        return;
      }
      if (!double.TryParse(txtPrice.Text, out double price) || price <= 0) {
        MessageBox.Show("Введите корректную цену.");
        return;
      }
      Room.Floor = (int)numFloor.Value;
      Room.Number = txtNumber.Text.Trim();
      Room.Category = txtCategory.Text.Trim();
      Room.PricePerNight = price;
      Room.Status = cbStatus.SelectedItem.ToString();
      DialogResult = DialogResult.OK;
      Close();
    }
  }
}