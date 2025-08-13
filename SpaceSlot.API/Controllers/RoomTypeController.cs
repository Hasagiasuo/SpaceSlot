using Microsoft.AspNetCore.Mvc;
using SpaceSlot.Application.DTO;
using SpaceSlot.Application.Services;
namespace SpaceSlot.API.Controllers;

[ApiController]
[Route("room-type")]
public class RoomTypeController(RoomTypeService roomTypeService) : ControllerBase
{
  private readonly RoomTypeService _service = roomTypeService;
  [HttpPost("create")]
  public async Task<IActionResult> CreateRoomType([FromBody] RoomTypeCreate dto)
  {
    return await _service.CreateRoomType(dto) ? Ok() : BadRequest();
  }
  [HttpGet("all")]
  public async Task<IActionResult> GetAllRoomTypes()
  {
    return Ok(await _service.GetAllRoomTypes());
  }
}