using Microsoft.EntityFrameworkCore;
using SpaceSlot.Domain.Models;
using SpaceSlot.Domain.Repositories;
using SpaceSlot.Storage.Context;

namespace SpaceSlot.Storage.Repositories;

public class UserRepository(SpaceDbContext dbContext) : IUserRepository
{
  private readonly SpaceDbContext _context = dbContext;
  public async Task<bool> ExistsByUsernameAsync(string username)
  {
    return await _context.Users.AnyAsync(u => u.Username == username); 
  }
  public async Task<bool> AddAsync(User entity)
  {
    if (await ExistsByUsernameAsync(entity.Username)) return false;
    await _context.Users.AddAsync(entity);
    return await _context.SaveChangesAsync() > 0;
  }
  public async Task<bool> DeleteAsync(User entity)
  {
    if (!await ExistsByUsernameAsync(entity.Username)) return false;
    _context.Users.Remove(entity);
    return await _context.SaveChangesAsync() > 0;
  }
  public async Task<List<User>> GetAllAsync()
  {
    return await _context.Users
      .AsNoTracking()
        .Include(u => u.Role)
        .Include(u => u.Room!)
          .ThenInclude(r => r.Type)
        .Include(u => u.Reservations)
          .ThenInclude(r => r.Room!)
            .ThenInclude(r => r.Type)
        .ToListAsync();
  }
  public async Task<User?> GetByIDAsync(int id)
  {
    return await _context.Users
      .AsNoTracking()
      .Include(u => u.Role)
      .Include(u => u.Room!)
        .ThenInclude(r => r.Type)
      .Include(u => u.Reservations)
        .ThenInclude(r => r.Room!)
          .ThenInclude(r => r.Type)
      .FirstOrDefaultAsync(i => i.ID == id);
  }
  public async Task<User?> GetByUsernameAsync(string username)
  {
    return await _context.Users
      .Include(u => u.Role)
      .Include(u => u.Room!)
        .ThenInclude(r => r.Type)
      .Include(u => u.Reservations)
        .ThenInclude(r => r.Room!)
          .ThenInclude(r => r.Type)
      .FirstOrDefaultAsync(i => i.Username == username);
  }
}