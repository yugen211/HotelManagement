using System.Collections.Generic;
using System.Data.SQLite;
using HotelManagement.Models;

namespace HotelManagement.Data {
  public class EmployeeRepository : BaseRepository {
    // Получить всех сотрудников
    public List<Employee> GetAllEmployees() {
      var list = new List<Employee>();
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "SELECT * FROM Employees";
        using (var cmd = new SQLiteCommand(sql, conn))
        using (var reader = cmd.ExecuteReader()) {
          while (reader.Read()) {
            list.Add(new Employee {
              Id = reader.GetInt32(0),
              FullName = reader.GetString(1),
              Position = reader.GetString(2)
            });
          }
        }
      }
      return list;
    }

    // Добавить сотрудника
    public void AddEmployee(Employee employee) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "INSERT INTO Employees (FullName, Position) VALUES (@name, @position)";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@name", employee.FullName);
          cmd.Parameters.AddWithValue("@position", employee.Position);
          cmd.ExecuteNonQuery();
        }
      }
    }

    // Удалить сотрудника
    public void DeleteEmployee(int id) {
      using (var conn = new SQLiteConnection(_connectionString)) {
        conn.Open();
        string sql = "DELETE FROM Employees WHERE Id=@id";
        using (var cmd = new SQLiteCommand(sql, conn)) {
          cmd.Parameters.AddWithValue("@id", id);
          cmd.ExecuteNonQuery();
        }
      }
    }
  }
}