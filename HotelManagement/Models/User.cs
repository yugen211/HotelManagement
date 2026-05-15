using System;
using System.ComponentModel;

namespace HotelManagement.Models {
  public class User {
    public int Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
    public bool IsBlocked { get; set; }
    public int FailedAttempts { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public bool FirstLogin { get; set; }
  }
}