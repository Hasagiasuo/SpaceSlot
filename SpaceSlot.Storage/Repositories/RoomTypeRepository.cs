using Microsoft.EntityFrameworkCore;
using SpaceSlot.Domain.Models;
using SpaceSlot.Domain.Repositories;
using SpaceSlot.Storage.Context;

namespace SpaceSlot.Storage.Repositories;

public class RoomTypeRepository(SpaceDbContext dbContext) : IRoomTypeRepository
{
  private readonly SpaceDbContext _context = dbContext;

  public async Task<bool> AddAsync(RoomType entity)
  {
    await _context.RoomTypes.AddAsync(entity);
    return await _context.SaveChangesAsync() > 0;
  }
  public async Task<bool> ExistsByTitleAsync(string title)
  {
    return await _context.RoomTypes.AnyAsync(x => x.Title == title);
  }
  public async Task<bool> DeleteAsync(RoomType entity)
  {
    _context.RoomTypes.Remove(entity);
    return await _context.SaveChangesAsync() > 0;
  }
  public Task<List<RoomType>> GetAllAsync()
  {
    return _context.RoomTypes.AsNoTracking().ToListAsync();
  }
  public async Task<RoomType?> GetByIDAsync(int id)
  {
    return await _context.RoomTypes.FirstOrDefaultAsync(x => x.ID == id);
  }
  public async Task<RoomType?> GetByTitleAsync(string title)
  {
    return await _context.RoomTypes.FirstOrDefaultAsync(x => x.Title == title);
  } 
}