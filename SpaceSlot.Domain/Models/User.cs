using System.Text.Json.Serialization;

namespace SpaceSlot.Domain.Models;

public class User
{
  public int ID { get; set; }
  public Room? Room { get; set; }
  public int? RoomID { get; set; }
  public required Role Role { get; set; } 
  public int RoleID { get; set; }
  public string Email { get; set; } = "";
  public string Token { get; set; } = "";
  public string Username { get; set; } = "";
  [JsonIgnore]
  public List<Reservation> Reservations { get; set; } = []; 
}