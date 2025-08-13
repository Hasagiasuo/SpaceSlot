using Microsoft.EntityFrameworkCore;
using SpaceSlot.Domain.Models;
using SpaceSlot.Domain.Repositories;
using SpaceSlot.Storage.Context;
namespace SpaceSlot.Storage.Repositories;

public class RoleRepository(SpaceDbContext dbContext) : IRoleRepository
{
  private readonly SpaceDbContext _context = dbContext;
  public async Task<bool> ExistsByTitleAsync(string title)
  {
    return await _context.Roles.AnyAsync(t => t.Title == title);
  }
  public async Task<bool> AddAsync(Role entity)
  {
    await _context.Roles.AddAsync(entity);
    return await _context.SaveChangesAsync() > 0;
  }
  public async Task<bool> DeleteAsync(Role entity)
  {
    if (!await ExistsByTitleAsync(entity.Title)) return false;
    _context.Roles.Remove(entity);
    return await _context.SaveChangesAsync() > 0;
  }
  public async Task<List<Role>> GetAllAsync()
  {
    return await _context.Roles.AsNoTracking().ToListAsync();
  }
  public async Task<Role?> GetByIDAsync(int id)
  {
    return await _context.Roles.FirstOrDefaultAsync(i => i.ID == id);
  }
}