using SpaceSlot.Domain.Repositories;
using SpaceSlot.Application.DTO;
using SpaceSlot.Domain.Models;
namespace SpaceSlot.Application.Services;

public class UserService(IUserRepository userRepository, IRoleRepository roleRepository)
{
  private readonly IUserRepository _userRepository = userRepository;
  private readonly IRoleRepository _roleRepository = roleRepository;
  private async Task<string> GenTokenAsync()
  {
    return "";
  }
  public async Task<bool> CreateAsync(UserCreate dto)
  {
    Role? role = await _roleRepository.GetByIDAsync(1);
    if (role == null) return false;
    User user = new()
    {
      Username = dto.Username,
      Role = role,
      RoleID = 1,
      Email = dto.Email,
      Token = await GenTokenAsync()
    };
    return await _userRepository.AddAsync(user);
  }
  public async Task<List<User>> GetAllAsync()
  {
    return await _userRepository.GetAllAsync();
  }
}