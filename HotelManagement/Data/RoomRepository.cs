using System.Collections.Generic;
using System.Data.SQLite;
using HotelManagement.Models;

namespace HotelManagement.Data {
  public class RoomRepository : BaseRepository {
    // Получить список всех номеров
    public List<Room> GetAllRooms() {
      var list = new List<Room>();
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "SELECT * FROM Rooms ORDER BY Floor, Number";
        using (var cmd = new SQLiteCommand(sql, conn))
        using (var reader = cmd.ExecuteReader()) {
          while (reader.Read()) {
            list.Add(new Room {
              Id = reader.GetInt32(0),
              Floor = reader.GetInt32(1),
              Number = reader.GetString(2),
              Category = reader.GetString(3),
              Status = reader.GetString(4),
              PricePerNight = reader.GetDouble(5)
            });
          }
        }
      }
      return list;
    }

    // Получить свободные чистые номера на период
    public List<Room> GetAvailableRooms(string checkIn, string checkOut) {
      var list = new List<Room>();
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = @"
                    SELECT * FROM Rooms 
                    WHERE Status = 'Чистый' 
                    AND Id NOT IN (
                        SELECT RoomId FROM Bookings 
                        WHERE RoomId IS NOT NULL 
                        AND Status IN ('Заселен', 'Подтверждено')
                        AND CheckInDate < @checkOut AND CheckOutDate > @checkIn
                    )
                    ORDER BY Floor, Number";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@checkIn", checkIn);
          cmd.Parameters.AddWithValue("@checkOut", checkOut);
          using (var reader = cmd.ExecuteReader()) {
            while (reader.Read()) {
              list.Add(new Room {
                Id = reader.GetInt32(0),
                Floor = reader.GetInt32(1),
                Number = reader.GetString(2),
                Category = reader.GetString(3),
                Status = reader.GetString(4),
                PricePerNight = reader.GetDouble(5)
              });
            }
          }
        }
      }
      return list;
    }

    // Добавить номер
    public void AddRoom(Room room) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "INSERT INTO Rooms (Floor, Number, Category, Status, PricePerNight) VALUES (@floor, @num, @cat, @status, @price)";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@floor", room.Floor);
          cmd.Parameters.AddWithValue("@num", room.Number);
          cmd.Parameters.AddWithValue("@cat", room.Category);
          cmd.Parameters.AddWithValue("@status", room.Status);
          cmd.Parameters.AddWithValue("@price", room.PricePerNight);
          cmd.ExecuteNonQuery();
        }
      }
    }

    // Обновить номер
    public void UpdateRoom(Room room) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "UPDATE Rooms SET Floor=@floor, Number=@num, Category=@cat, Status=@status, PricePerNight=@price WHERE Id=@id";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@floor", room.Floor);
          cmd.Parameters.AddWithValue("@num", room.Number);
          cmd.Parameters.AddWithValue("@cat", room.Category);
          cmd.Parameters.AddWithValue("@status", room.Status);
          cmd.Parameters.AddWithValue("@price", room.PricePerNight);
          cmd.Parameters.AddWithValue("@id", room.Id);
          cmd.ExecuteNonQuery();
        }
      }
    }

    // Удалить номер
    public void DeleteRoom(int id) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "DELETE FROM Rooms WHERE Id=@id";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@id", id);
          cmd.ExecuteNonQuery();
        }
      }
    }

    // Изменить статус номера
    public void ChangeRoomStatus(int roomId, string newStatus) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "UPDATE Rooms SET Status = @status WHERE Id = @id";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@status", newStatus);
          cmd.Parameters.AddWithValue("@id", roomId);
          cmd.ExecuteNonQuery();
        }
      }
    }
  }
}