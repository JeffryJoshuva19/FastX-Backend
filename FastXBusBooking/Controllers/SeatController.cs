using FastXBusBooking.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
[EnableCors("DefaultCORS")]

public class SeatController : ControllerBase
{
    private readonly ISeatService _service;

    public SeatController(ISeatService service)
    {
        _service = service;
    }

    [HttpPost]
    //[Authorize(Roles = "2")] // Only BusOperator
    public async Task<IActionResult> Add([FromBody] SeatRequestDto dto)
    {
        var result = await _service.AddAsync(dto);
        return CreatedAtAction(nameof(GetByBus), new { busId = dto.BusId }, result);
    }

    [HttpPost("bulk")]
    //[Authorize(Roles = "2")] // Uncomment this if needed
    public async Task<IActionResult> AddMultiple([FromBody] List<SeatRequestDto> dtoList)
    {
        if (dtoList == null || !dtoList.Any())
            return BadRequest("Seat list is empty.");

        var result = await _service.AddBulkAsync(dtoList);
        return Ok(result);
    }


    [HttpGet("bus/{busId}")]
    public async Task<IActionResult> GetByBus(int busId)
    {
        return Ok(await _service.GetByBusIdAsync(busId));
    }

    [HttpDelete("{seatId}")]
    public async Task<IActionResult> Delete(int seatId)
    {
        var deleted = await _service.DeleteAsync(seatId);
        return deleted ? NoContent() : NotFound();
    }
}
