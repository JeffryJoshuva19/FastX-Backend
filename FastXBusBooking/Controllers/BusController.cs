using FastXBusBooking.Interfaces;
using FastXBusBooking.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
[EnableCors("DefaultCORS")]

public class BusController : ControllerBase
{
    private readonly IBusService _service;

    public BusController(IBusService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id) => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "2")]
    public async Task<IActionResult> Add(BusRequestDto dto)
    {
        var result = await _service.AddAsync(dto);
        return Ok(result); // returns BusResponseDto
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, BusRequestDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return Ok(result); // returns BusResponseDto
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await _service.DeleteAsync(id));

    [HttpGet("amenities")]
    public async Task<IActionResult> GetAllAmenities()
    {
        var amenities = await _service.GetAllAmenitiesAsync();
        return Ok(amenities);
    }

    [HttpGet("{busId}/amenities")]
    public async Task<IActionResult> GetAmenitiesByBusId(int busId)
    {
        var amenities = await _service.GetAmenitiesByBusIdAsync(busId);
        return Ok(amenities);
    }

    [HttpPost("{busId}/amenities")]
    public async Task<IActionResult> AddAmenitiesToBus(int busId, [FromBody] List<int> amenityIds)
    {
        await _service.AddAmenitiesToBusAsync(busId, amenityIds);
        return NoContent();
    }

    [HttpDelete("{busId}/amenities/{amenityId}")]
    public async Task<IActionResult> RemoveAmenityFromBus(int busId, int amenityId)
    {
        await _service.RemoveAmenityFromBusAsync(busId, amenityId);
        return NoContent();
    }
}
