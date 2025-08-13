using SpaceSlot.Domain.Models;

namespace SpaceSlot.Domain.Repositories;

public interface IRoomRepository : IRepository<Room>
{
  Task<Room?> GetByTitleAsync(string title);
  Task<bool> ExistsByTitleAsync(string title);
}