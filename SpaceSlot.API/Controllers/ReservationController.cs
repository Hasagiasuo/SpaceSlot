using Microsoft.AspNetCore.Mvc;
using SpaceSlot.Application.Services;
using SpaceSlot.Application.DTO;

namespace SpaceSlot.API.Controllers;

[ApiController]
[Route("reservation")]
public class ReservationController(ReservationService reservationService) : ControllerBase
{
  private readonly ReservationService _service = reservationService;
  [HttpPost("create")]
  public async Task<IActionResult> CreateReservation([FromBody] ReservationCreate dto)
  {
    return await _service.CreateReservationAsync(dto) ? Ok() : BadRequest();
  }
  [HttpGet("all")]
  public async Task<IActionResult> GetAllReservations()
  {
    return Ok(await _service.GetAllAsync());
  }
}