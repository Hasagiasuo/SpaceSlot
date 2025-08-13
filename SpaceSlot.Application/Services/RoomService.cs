using SpaceSlot.Application.DTO;
using SpaceSlot.Domain.Models;
using SpaceSlot.Domain.Repositories;

namespace SpaceSlot.Application.Services;

public class RoomService(IRoomRepository roomRepository, IUserRepository userRepository, IRoomTypeRepository roomTypeRepository)
{
  private readonly IRoomRepository _roomRepository = roomRepository;
  private readonly IUserRepository _userRepository = userRepository;
  private readonly IRoomTypeRepository _roomTypeRepository = roomTypeRepository;
  public async Task<bool> CreateAsync(RoomCreate dto)
  {
    RoomType? type = await _roomTypeRepository .GetByTitleAsync(dto.TypeTitle);
    if (type == null) return false;
    Room room = new()
    {
      Type = type,
      TypeID = type.ID,
      IsBusy = false,
      UsersNow = 0,
      Capacity = dto.Capacity,
      Title = dto.Title,
      EndWork = dto.EndWork,
      StartWork = dto.StartWork
    };
    return await _roomRepository.AddAsync(room);
  }
  public async Task<List<Room>> GetAllRooms()
  {
    return await _roomRepository.GetAllAsync();
  }
}