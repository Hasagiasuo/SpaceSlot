using SpaceSlot.Domain.Models;
namespace SpaceSlot.Domain.Repositories;

public interface IRoleRepository : IRepository<Role>
{
  Task<bool> ExistsByTitleAsync(string title);
}