using FastXBusBooking.Interfaces;
using FastXBusBooking.Models.DTOs;
using FastXBusBooking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace FastXBusBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("DefaultCORS")]

    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _service;

        public ScheduleController(IScheduleService service)
        {
            _service = service;
        }
        //[Authorize(Roles = "2")]
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }
        //[Authorize(Roles = "2")]
        [HttpPost]
        public async Task<IActionResult> Add(ScheduleRequestDto dto)
        {
            var added = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = added.ScheduleId }, added);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ScheduleRequestDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
        [HttpPost("search")]
        public async Task<IActionResult> SearchSchedules([FromBody] SearchRequestDto request)
        {
            var result = await _service.SearchSchedulesAsync(request);
            if (result == null || !result.Any())
                return NotFound("No schedules found for the given criteria.");

            return Ok(result);
        }

    }
}
