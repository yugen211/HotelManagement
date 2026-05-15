using System;
using System.Collections.Generic;
using System.Data.SQLite;
using HotelManagement.Models;

namespace HotelManagement.Data {
  public class BookingRepository : BaseRepository {
    // Получить список всех бронирований
    public List<Booking> GetAllBookings() {
      var list = new List<Booking>();
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "SELECT * FROM Bookings ORDER BY CheckInDate DESC";
        using (var cmd = new SQLiteCommand(sql, conn))
        using (var reader = cmd.ExecuteReader()) {
          while (reader.Read()) {
            list.Add(new Booking {
              Id = reader.GetInt32(0),
              GuestId = reader.GetInt32(1),
              RoomId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
              CheckInDate = reader.GetDateTime(3),
              CheckOutDate = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4),
              Status = reader.GetString(5),
              TotalAmount = reader.GetDouble(6)
            });
          }
        }
      }
      return list;
    }

    // Добавить бронирование
    public void AddBooking(Booking booking) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = @"INSERT INTO Bookings (GuestId, RoomId, CheckInDate, CheckOutDate, Status, TotalAmount) 
                               VALUES (@guestId, @roomId, @checkIn, @checkOut, @status, @total)";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@guestId", booking.GuestId);
          cmd.Parameters.AddWithValue("@roomId", booking.RoomId.HasValue ? (object)booking.RoomId.Value : DBNull.Value);
          cmd.Parameters.AddWithValue("@checkIn", booking.CheckInDate.ToString("yyyy-MM-dd"));
          cmd.Parameters.AddWithValue("@checkOut", booking.CheckOutDate.HasValue ? booking.CheckOutDate.Value.ToString("yyyy-MM-dd") : (object)DBNull.Value);
          cmd.Parameters.AddWithValue("@status", booking.Status);
          cmd.Parameters.AddWithValue("@total", booking.TotalAmount);
          cmd.ExecuteNonQuery();
        }
      }
    }

    // Обновить бронирование
    public void UpdateBooking(Booking booking) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = @"UPDATE Bookings SET GuestId=@guestId, RoomId=@roomId, CheckInDate=@checkIn, 
                               CheckOutDate=@checkOut, Status=@status, TotalAmount=@total WHERE Id=@id";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@guestId", booking.GuestId);
          cmd.Parameters.AddWithValue("@roomId", booking.RoomId.HasValue ? (object)booking.RoomId.Value : DBNull.Value);
          cmd.Parameters.AddWithValue("@checkIn", booking.CheckInDate.ToString("yyyy-MM-dd"));
          cmd.Parameters.AddWithValue("@checkOut", booking.CheckOutDate.HasValue ? booking.CheckOutDate.Value.ToString("yyyy-MM-dd") : (object)DBNull.Value);
          cmd.Parameters.AddWithValue("@status", booking.Status);
          cmd.Parameters.AddWithValue("@total", booking.TotalAmount);
          cmd.Parameters.AddWithValue("@id", booking.Id);
          cmd.ExecuteNonQuery();
        }
      }
    }

    // Отменить бронирование
    public void CancelBooking(int bookingId) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "UPDATE Bookings SET Status = 'Отменено' WHERE Id = @id";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@id", bookingId);
          cmd.ExecuteNonQuery();
        }
      }
    }
  }
}