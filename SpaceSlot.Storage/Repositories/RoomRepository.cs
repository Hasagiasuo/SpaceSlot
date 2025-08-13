using Microsoft.EntityFrameworkCore;
using SpaceSlot.Domain.Models;
using SpaceSlot.Domain.Repositories;
using SpaceSlot.Storage.Context;

namespace SpaceSlot.Storage.Repositories;

public class RoomRepository(SpaceDbContext dbContext) : IRoomRepository
{
  private readonly SpaceDbContext _context = dbContext;
  public async Task<bool> AddAsync(Room entity)
  {
    await _context.Rooms.AddAsync(entity);
    return await _context.SaveChangesAsync() > 0;
  }
  public async Task<bool> DeleteAsync(Room entity)
  {
    _context.Remove(entity);
    return await _context.SaveChangesAsync() > 0;
  }
  public async Task<bool> ExistsByTitleAsync(string title)
  {
    return await _context.Rooms.AnyAsync(x => x.Title == title);
  }
  public Task<List<Room>> GetAllAsync()
  {
    return _context.Rooms
      .Include(x => x.Users)
      .Include(r => r.Reservations)
      .Include(t => t.Type)
      .AsNoTracking()
      .ToListAsync();
  }
  public async Task<Room?> GetByIDAsync(int id)
  {
    return await _context.Rooms
      .AsNoTracking()
      .Include(x => x.Users)
      .Include(r => r.Reservations)
      .Include(t => t.Type)
      .FirstOrDefaultAsync(u => u.ID == id);
  }
  public async Task<Room?> GetByTitleAsync(string title)
  {
    return await _context.Rooms
      .Include(x => x.Users)
      .Include(r => r.Reservations)
      .Include(t => t.Type)
      .FirstOrDefaultAsync(x => x.Title == title);
  }
}