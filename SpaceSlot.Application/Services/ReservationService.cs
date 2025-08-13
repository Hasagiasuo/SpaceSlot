using SpaceSlot.Application.DTO;
using SpaceSlot.Domain.Models;
using SpaceSlot.Domain.Repositories;

namespace SpaceSlot.Application.Services;

public class ReservationService(IRoomRepository roomRepository, IUserRepository userRepository, IReservationRepository reservationRepository)
{
  private readonly IRoomRepository _roomRepository = roomRepository;
  private readonly IUserRepository _userRepository = userRepository;
  private readonly IReservationRepository _reservationRepository = reservationRepository;
  public async Task<bool> CreateReservationAsync(ReservationCreate dto)
  {
    DateTime startReserve = DateTime.Now;
    User? user = await _userRepository.GetByUsernameAsync(dto.Username);
    if (user == null) return false;
    Room? room = await _roomRepository.GetByTitleAsync(dto.RoomTitle);
    if (room == null) return false;
    if (room.EndWork < dto.EndReserve) return false;
    user.Room = room;
    user.RoomID = room.ID;
    Reservation reservation = new()
    {
      UID = user.ID,
      User = user,
      Room = room,
      RoomID = room.ID,
      StartReserve = startReserve,
      EndReserve = dto.EndReserve
    };
    return await _reservationRepository.AddAsync(reservation);
  }
  public async Task<List<Reservation>> GetAllAsync()
  {
    return await _reservationRepository.GetAllAsync();
  } 
}