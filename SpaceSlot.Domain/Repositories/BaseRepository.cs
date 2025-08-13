namespace SpaceSlot.Domain.Repositories;

public interface IRepository<T>
{
  Task<T?> GetByIDAsync(int id);
  Task<List<T>> GetAllAsync();
  Task<bool> AddAsync(T entity);
  Task<bool> DeleteAsync(T entity);
}