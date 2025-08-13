using System.Text.Json.Serialization;

namespace SpaceSlot.Domain.Models;

public class Room
{
  public int ID { get; set; }
  public required RoomType Type { get; set; }
  public int TypeID { get; set; }
  public bool IsBusy { get; set; }
  public int UsersNow { get; set; }
  public int Capacity { get; set; }
  public string Title { get; set; } = "";
  public DateTime EndWork { get; set; }
  public DateTime StartWork { get; set; }
  [JsonIgnore]
  public List<Reservation> Reservations { get; set; } = [];
  [JsonIgnore]
  public List<User> Users { get; set; } = [];
}