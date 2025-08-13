namespace SpaceSlot.Domain.Models;

public class Reservation
{
  public int ID { get; set; }
  public int UID { get; set; }
  public required User User { get; set; }
  public required Room Room { get; set; }
  public required int RoomID { get; set; }
  public DateTime EndReserve { get; set; }
  public DateTime StartReserve { get; set; }
}