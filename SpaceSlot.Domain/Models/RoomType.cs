using System.Text.Json.Serialization;

namespace SpaceSlot.Domain.Models;

public class RoomType
{
  public int ID { get; set; }
  public string Title { get; set; } = "";
  [JsonIgnore]
  public List<Room> Rooms { get; set; } = [];
}