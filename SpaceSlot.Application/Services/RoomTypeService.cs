using SpaceSlot.Domain.Repositories;
using SpaceSlot.Application.DTO;
using SpaceSlot.Domain.Models;
namespace SpaceSlot.Application.Services;

public class RoomTypeService(IRoomTypeRepository roomTypeRepository)
{
  private readonly IRoomTypeRepository _roomTypeRepository = roomTypeRepository;
  public async Task<bool> CreateRoomType(RoomTypeCreate dto)
  {
    RoomType roomType = new()
    {
      Title = dto.Title
    };
    return await _roomTypeRepository.AddAsync(roomType);
  }
  public async Task<List<RoomType>> GetAllRoomTypes()
  {
    return await _roomTypeRepository.GetAllAsync();
  }
} 