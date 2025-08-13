using Microsoft.AspNetCore.Mvc;
using SpaceSlot.Application.Services;
using SpaceSlot.Application.DTO;
namespace SpaceSlot.API.Controllers;

[ApiController]
[Route("role")]
public class RoleController(RoleService roleService) : ControllerBase
{
  private readonly RoleService _service = roleService;
  [HttpPost("create")]
  public async Task<IActionResult> CreateRole([FromBody] RoleCreate dto)
  {
    return await _service.CreateAsync(dto) ? Ok() : BadRequest();
  }
  [HttpGet("all")]
  public async Task<IActionResult> GetAllRoles()
  {
    return Ok(await _service.GetAllAsync());
  }
}