using System;

namespace HotelManagement.Models {
  public class CleaningTask {
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int EmployeeId { get; set; }
    public DateTime AssignedDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public string Status { get; set; }
  }
}