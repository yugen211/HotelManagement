using System;
using System.Collections.Generic;
using System.Data.SQLite;
using HotelManagement.Models;

namespace HotelManagement.Data {
  public class CleaningTaskRepository : BaseRepository {
    // Получить все задания уборки
    public List<CleaningTask> GetAllCleaningTasks() {
      var list = new List<CleaningTask>();
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "SELECT * FROM CleaningTasks ORDER BY AssignedDate DESC";
        using (var cmd = new SQLiteCommand(sql, conn))
        using (var reader = cmd.ExecuteReader()) {
          while (reader.Read()) {
            list.Add(new CleaningTask {
              Id = reader.GetInt32(0),
              RoomId = reader.GetInt32(1),
              EmployeeId = reader.GetInt32(2),
              AssignedDate = reader.GetDateTime(3),
              CompletedDate = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4),
              Status = reader.GetString(5)
            });
          }
        }
      }
      return list;
    }

    // Добавить задание уборки
    public void AddCleaningTask(CleaningTask task) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "INSERT INTO CleaningTasks (RoomId, EmployeeId, AssignedDate, Status) VALUES (@roomId, @empId, @date, @status)";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@roomId", task.RoomId);
          cmd.Parameters.AddWithValue("@empId", task.EmployeeId);
          cmd.Parameters.AddWithValue("@date", task.AssignedDate.ToString("yyyy-MM-dd"));
          cmd.Parameters.AddWithValue("@status", task.Status);
          cmd.ExecuteNonQuery();
        }
      }
    }

    // Выполнить задание уборки
    public void CompleteCleaningTask(int taskId) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "UPDATE CleaningTasks SET Status = 'Выполнено', CompletedDate = @completed WHERE Id = @id";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@completed", DateTime.Now.ToString("yyyy-MM-dd"));
          cmd.Parameters.AddWithValue("@id", taskId);
          cmd.ExecuteNonQuery();
        }
      }
    }
  }
}