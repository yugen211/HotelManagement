using HotelManagement.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace HotelManagement.Data {
  public class GuestRepository : BaseRepository {
    // Получить список всех гостей
    public List<Guest> GetAllGuests() {
      var list = new List<Guest>();
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "SELECT * FROM Guests ORDER BY FullName";
        using (var cmd = new SQLiteCommand(sql, conn))
        using (var reader = cmd.ExecuteReader()) {
          while (reader.Read()) {
            list.Add(new Guest {
              Id = reader.GetInt32(0),
              FullName = reader.GetString(1),
              Phone = reader.IsDBNull(2) ? null : reader.GetString(2),
              Passport = reader.IsDBNull(3) ? null : reader.GetString(3)
            });
          }
        }
      }
      return list;
    }

    // Добавить гостя
    public void AddGuest(Guest guest) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "INSERT INTO Guests (FullName, Phone, Passport) VALUES (@name, @phone, @passport)";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@name", guest.FullName);
          cmd.Parameters.AddWithValue("@phone", guest.Phone ?? (object)DBNull.Value);
          cmd.Parameters.AddWithValue("@passport", guest.Passport ?? (object)DBNull.Value);
          cmd.ExecuteNonQuery();
        }
      }
    }

    // Обновить данные гостя
    public void UpdateGuest(Guest guest) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "UPDATE Guests SET FullName=@name, Phone=@phone, Passport=@passport WHERE Id=@id";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@name", guest.FullName);
          cmd.Parameters.AddWithValue("@phone", guest.Phone ?? (object)DBNull.Value);
          cmd.Parameters.AddWithValue("@passport", guest.Passport ?? (object)DBNull.Value);
          cmd.Parameters.AddWithValue("@id", guest.Id);
          cmd.ExecuteNonQuery();
        }
      }
    }

    // Удалить гостя
    public void DeleteGuest(int id) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "DELETE FROM Guests WHERE Id=@id";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@id", id);
          cmd.ExecuteNonQuery();
        }
      }
    }
  }
}