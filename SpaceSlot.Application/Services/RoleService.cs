using SpaceSlot.Application.DTO;
using SpaceSlot.Domain.Models;
using SpaceSlot.Domain.Repositories;

namespace SpaceSlot.Application.Services;

public class RoleService(IRoleRepository repository)
{
  private readonly IRoleRepository _repository = repository;
  public async Task<bool> CreateAsync(RoleCreate dto)
  {
    Role role = new()
    {
      Title = dto.Title
    };
    return await _repository.AddAsync(role);
  }
  public async Task<List<Role>> GetAllAsync()
  {
    return await _repository.GetAllAsync();
  }
}