using Microsoft.AspNetCore.Mvc;
using SpaceSlot.Application.Services;
using SpaceSlot.Application.DTO;
namespace SpaceSlot.API.Controllers;

[ApiController]
[Route("users")]
public class UserController(UserService userService) : ControllerBase
{
  private readonly UserService _service = userService;
  [HttpPost("create")]
  public async Task<IActionResult> CreateUser([FromBody] UserCreate dto)
  {
    return await _service.CreateAsync(dto) ? Ok() : BadRequest();
  }
  [HttpGet("all")]
  public async Task<IActionResult> GetAllUsers()
  {
    return Ok(await _service.GetAllAsync());
  }
}