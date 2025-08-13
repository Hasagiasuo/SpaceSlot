using Microsoft.EntityFrameworkCore;
using SpaceSlot.Domain.Models;
using SpaceSlot.Domain.Repositories;
using SpaceSlot.Storage.Context;

namespace SpaceSlot.Storage.Repositories;

public class ReservationRepository(SpaceDbContext dbContext) : IReservationRepository
{
  private readonly SpaceDbContext _context = dbContext;
  public async Task<bool> AddAsync(Reservation entity)
  {
    await _context.Reservations.AddAsync(entity);
    return await _context.SaveChangesAsync() > 0;
  }
  public async Task<bool> DeleteAsync(Reservation entity)
  {
    _context.Reservations.Remove(entity);
    return await _context.SaveChangesAsync() > 0;
  }
  public async Task<List<Reservation>> GetAllAsync()
  {
    return await _context.Reservations
      .AsNoTracking()
      .Include(u => u.User) 
      .Include(r => r.Room)
      .ToListAsync();
  }
  public async Task<Reservation?> GetByIDAsync(int id)
  {
    return await _context.Reservations
      .AsNoTracking()
      .Include(u => u.User) 
      .Include(r => r.Room)
      .FirstOrDefaultAsync(r => r.ID == id);
  }
}