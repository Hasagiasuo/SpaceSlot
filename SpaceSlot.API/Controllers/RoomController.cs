using Microsoft.AspNetCore.Mvc;
using SpaceSlot.Application.DTO;
using SpaceSlot.Application.Services;

namespace SpaceSlot.API.Controllers;

[ApiController]
[Route("room")]
public class RoomController(RoomService roomService) : ControllerBase
{
  private readonly RoomService _service = roomService;
  [HttpPost("create")]
  public async Task<IActionResult> CreateRoom([FromBody] RoomCreate dto)
  {
    return await _service.CreateAsync(dto) ? Ok() : BadRequest();
  }
  [HttpGet("all")]
  public async Task<IActionResult> GetAllRooms()
  {
    return Ok(await _service.GetAllRooms());
  }
}