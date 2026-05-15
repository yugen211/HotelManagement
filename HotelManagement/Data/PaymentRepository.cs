using System;
using System.Collections.Generic;
using System.Data.SQLite;
using HotelManagement.Models;

namespace HotelManagement.Data {
  public class PaymentRepository : BaseRepository {
    // Получить все платежи
    public List<Payment> GetAllPayments() {
      var list = new List<Payment>();
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "SELECT * FROM Payments ORDER BY PaymentDate DESC";
        using (var cmd = new SQLiteCommand(sql, conn))
        using (var reader = cmd.ExecuteReader()) {
          while (reader.Read()) {
            list.Add(new Payment {
              Id = reader.GetInt32(0),
              BookingId = reader.GetInt32(1),
              Amount = reader.GetDouble(2),
              PaymentDate = reader.GetDateTime(3),
              PaymentMethod = reader.GetString(4)
            });
          }
        }
      }
      return list;
    }

    // Получить платежи по бронированию
    public List<Payment> GetPaymentsByBooking(int bookingId) {
      var list = new List<Payment>();
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "SELECT * FROM Payments WHERE BookingId = @bookingId ORDER BY PaymentDate DESC";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@bookingId", bookingId);
          using (var reader = cmd.ExecuteReader()) {
            while (reader.Read()) {
              list.Add(new Payment {
                Id = reader.GetInt32(0),
                BookingId = reader.GetInt32(1),
                Amount = reader.GetDouble(2),
                PaymentDate = reader.GetDateTime(3),
                PaymentMethod = reader.GetString(4)
              });
            }
          }
        }
      }
      return list;
    }

    // Добавить платёж
    public void AddPayment(Payment payment) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "INSERT INTO Payments (BookingId, Amount, PaymentDate, PaymentMethod) VALUES (@bookingId, @amount, @date, @method)";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@bookingId", payment.BookingId);
          cmd.Parameters.AddWithValue("@amount", payment.Amount);
          cmd.Parameters.AddWithValue("@date", payment.PaymentDate.ToString("yyyy-MM-dd"));
          cmd.Parameters.AddWithValue("@method", payment.PaymentMethod);
          cmd.ExecuteNonQuery();
        }
      }
    }
  }
}