using SpaceSlot.Domain.Models;
namespace SpaceSlot.Application.DTO;

public class RoomCreate(string title, string typeTitle, int capacity, DateTime endWork, DateTime startWork)
{
  public string Title { get; set; } = title;
  public string TypeTitle { get; set; } = typeTitle;
  public int Capacity { get; set; } = capacity;
  public DateTime EndWork { get; set; } = endWork;
  public DateTime StartWork { get; set; } = startWork;
}