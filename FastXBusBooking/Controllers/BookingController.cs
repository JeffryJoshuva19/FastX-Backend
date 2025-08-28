using FastXBusBooking.Interfaces;
using FastXBusBooking.Models.DTOs;
using FastXBusBooking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FastXBusBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "3")] // Normal user
    [EnableCors("DefaultCORS")]

    public class BookingController : ControllerBase
    {
        private readonly IBookingService _service;

        public BookingController(IBookingService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Book([FromBody] BookingRequestDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _service.BookAsync(dto, userId);
            return Ok(result);
        }
        [HttpGet("my-bookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var bookings = await _service.GetBookingsByUserIdAsync(userId);
            return Ok(bookings);
        }

        [HttpPost("cancel/{bookingId}")]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _service.CancelBookingAsync(bookingId, userId);
            return result ? Ok("Booking cancelled successfully.") : BadRequest("Unable to cancel booking.");
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PaginatedResponeDto<BookingResponseDto>>> GetPagedBookings([FromQuery] int pageNumber, [FromQuery] int pageSize)
        {
            var result = await _service.GetBookingsAsync(pageNumber, pageSize);
            return Ok(result);  
        }


        //[HttpGet("my-bookings")]
        //[Authorize(Roles = "3")] // Or "BusOperator" if needed
        //public async Task<IActionResult> GetMyBookings()
        //{
        //    var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        //    var bookings = await _service.GetBookingsByUserIdAsync(userId);

        //    if (bookings == null || bookings.Count == 0)
        //        return NotFound("No bookings found.");

        //    return Ok(bookings);
        //}

        


    }

    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "3")] // Normal user
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentController(IPaymentService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Pay([FromBody] PaymentRequestDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _service.PayAsync(dto, userId);
            return Ok(result);
        }
    }
    

}

