using SpaceSlot.Domain.Models;
namespace SpaceSlot.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
  Task<bool> ExistsByUsernameAsync(string username);
  Task<User?> GetByUsernameAsync(string username);
}