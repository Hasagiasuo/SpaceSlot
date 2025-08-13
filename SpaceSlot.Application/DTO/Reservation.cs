using SpaceSlot.Domain.Models;

namespace SpaceSlot.Application.DTO;

public class ReservationCreate(string username, string roomTitle, DateTime endReserve)
{
  public string Username { get; set; } = username;
  public string RoomTitle { get; set; } = roomTitle;
  public DateTime EndReserve { get; set; } = endReserve;
}