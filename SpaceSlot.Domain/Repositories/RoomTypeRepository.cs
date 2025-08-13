using SpaceSlot.Domain.Models;

namespace SpaceSlot.Domain.Repositories;

public interface IRoomTypeRepository : IRepository<RoomType>
{
  Task<bool> ExistsByTitleAsync(string title);
  Task<RoomType?> GetByTitleAsync(string title);
}