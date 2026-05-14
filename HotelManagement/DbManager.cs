using System;
using System.Collections.Generic;
using System.Data.SQLite;
using HotelManagement.Models;

namespace HotelManagement {
  public class DbManager {
    private readonly string _connectionString = $"Data Source={AppDomain.CurrentDomain.BaseDirectory}hotel.db;Version=3;";

    public User GetUserByUsername(string username) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "SELECT * FROM Users WHERE Username = @uname";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@uname", username);
          using (var reader = cmd.ExecuteReader()) {
            if (reader.Read()) {
              return new User {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                Password = reader.GetString(2),
                Role = reader.GetString(3),
                IsBlocked = reader.GetInt32(4) == 1,
                FailedAttempts = reader.GetInt32(5),
                LastLoginDate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                FirstLogin = reader.GetInt32(7) == 1
              };
            }
          }
        }
      }
      return null;
    }

    public void UpdateUser(User user) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = @"UPDATE Users SET Password=@pass, Role=@role, IsBlocked=@blocked, 
                               FailedAttempts=@attempts, LastLoginDate=@last, FirstLogin=@first
                               WHERE Id=@id";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@pass", user.Password);
          cmd.Parameters.AddWithValue("@role", user.Role);
          cmd.Parameters.AddWithValue("@blocked", user.IsBlocked ? 1 : 0);
          cmd.Parameters.AddWithValue("@attempts", user.FailedAttempts);
          cmd.Parameters.AddWithValue("@last", user.LastLoginDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? (object)DBNull.Value);
          cmd.Parameters.AddWithValue("@first", user.FirstLogin ? 1 : 0);
          cmd.Parameters.AddWithValue("@id", user.Id);
          cmd.ExecuteNonQuery();
        }
      }
    }

    public List<User> GetAllUsers() {
      var list = new List<User>();
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "SELECT * FROM Users";
        using (var cmd = new SQLiteCommand(sql, conn))
        using (var reader = cmd.ExecuteReader()) {
          while (reader.Read()) {
            list.Add(new User {
              Id = reader.GetInt32(0),
              Username = reader.GetString(1),
              Password = reader.GetString(2),
              Role = reader.GetString(3),
              IsBlocked = reader.GetInt32(4) == 1,
              FailedAttempts = reader.GetInt32(5),
              LastLoginDate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
              FirstLogin = reader.GetInt32(7) == 1
            });
          }
        }
      }
      return list;
    }

    public void AddUser(string username, string plainPassword, string role) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "INSERT INTO Users (Username, Password, Role, FirstLogin) VALUES (@uname, @pass, @role, 1)";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@uname", username);
          cmd.Parameters.AddWithValue("@pass", plainPassword);
          cmd.Parameters.AddWithValue("@role", role);
          cmd.ExecuteNonQuery();
        }
      }
    }

    public double GetOccupancyPercent() {
      DateTime now = DateTime.Now;
      DateTime start = new DateTime(now.Year, now.Month, 1);
      DateTime end = start.AddMonths(1).AddDays(-1);
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = @"
                    SELECT ROUND(
                        CAST(SUM(julianday(COALESCE(CheckOutDate, @end)) - julianday(CheckInDate)) AS REAL) 
                        / ( (SELECT COUNT(*) FROM Rooms) * CAST(julianday(@end) - julianday(@start) + 1 AS INTEGER) ) * 100
                    , 2)
                    FROM Bookings
                    WHERE CheckInDate <= @end AND (CheckOutDate IS NULL OR CheckOutDate >= @start)
                ";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@start", start.ToString("yyyy-MM-dd"));
          cmd.Parameters.AddWithValue("@end", end.ToString("yyyy-MM-dd"));
          object result = cmd.ExecuteScalar();
          return result == DBNull.Value ? 0 : Convert.ToDouble(result);
        }
      }
    }
  }
}