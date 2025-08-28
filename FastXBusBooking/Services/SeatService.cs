using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FastXBusBooking.Services
{
    public class SeatService : ISeatService
    {
        private readonly IRepository<int, Seat> _repo;
        private readonly FastXDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SeatService(
            IRepository<int, Seat> repo,
            FastXDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _repo = repo;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // ✅ Add single seat (optional, but included if needed)
        public async Task<SeatResponseDto> AddAsync(SeatRequestDto dto)
        {
            int userId = _httpContextAccessor.HttpContext != null
        ? int.Parse(_httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0")
        : 0;

            // ✅ Get BusOperator entry linked to this user
            var operatorEntry = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);
            if (operatorEntry == null)
                throw new UnauthorizedAccessException("You are not authorized to add seats.");

            // ✅ Ensure the bus belongs to the current operator
            var bus = await _context.Buses.FindAsync(dto.BusId);
            if (bus == null || bus.OperatorId != operatorEntry.OperatorId)
                throw new UnauthorizedAccessException("You can only add seats to your own bus.");

            var seat = new Seat
            {
                BusId = dto.BusId,
                SeatNumber = dto.SeatNumber,
                IsSleeper = dto.IsSleeper,
                IsWindow = dto.IsWindow
            };

            var added = await _repo.Add(seat);

            return new SeatResponseDto
            {
                SeatId = added.SeatId,
                BusId = added.BusId,
                SeatNumber = added.SeatNumber,
                IsSleeper = added.IsSleeper,
                IsWindow = added.IsWindow
            };
        }

        // ✅ Add seats in bulk (List of JSON objects)
        public async Task<IEnumerable<SeatResponseDto>> AddBulkAsync(List<SeatRequestDto> dtoList)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var responseList = new List<SeatResponseDto>();

            // ✅ Get the BusOperator entry for this logged-in user
            var operatorEntry = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);
            if (operatorEntry == null)
                throw new UnauthorizedAccessException("You are not authorized to add seats.");

            foreach (var dto in dtoList)
            {
                // ✅ Validate if bus belongs to this operator
                var bus = await _context.Buses.FindAsync(dto.BusId);
                if (bus == null || bus.OperatorId != operatorEntry.OperatorId)
                    throw new UnauthorizedAccessException("You can only add seats to your own bus.");

                var seat = new Seat
                {
                    BusId = dto.BusId,
                    SeatNumber = dto.SeatNumber,
                    IsSleeper = dto.IsSleeper,
                    IsWindow = dto.IsWindow
                };

                var added = await _repo.Add(seat);

                responseList.Add(new SeatResponseDto
                {
                    SeatId = added.SeatId,
                    BusId = added.BusId,
                    SeatNumber = added.SeatNumber,
                    IsSleeper = added.IsSleeper,
                    IsWindow = added.IsWindow
                });
            }

            return responseList;
        }

        // ✅ Get seats by BusId
        public async Task<IEnumerable<SeatResponseDto>> GetByBusIdAsync(int busId)
        {
            // 1. Get the logged-in user ID from JWT
            var userId = int.Parse(_httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value);

            // 2. Get the BusOperator for the logged-in user
            var operatorEntry = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);
            if (operatorEntry == null)
                throw new UnauthorizedAccessException("You are not authorized to view seats.");

            // 3. Get the bus and check if it belongs to this operator
            var bus = await _context.Buses.FindAsync(busId);
            if (bus == null || bus.OperatorId != operatorEntry.OperatorId)
                throw new UnauthorizedAccessException("You can only view seats of your own bus.");

            // 4. Proceed to get and return seats for this bus
            var allSeats = await _repo.GetAll();
            return allSeats
                .Where(s => s.BusId == busId)
                .Select(s => new SeatResponseDto
                {
                    SeatId = s.SeatId,
                    BusId = s.BusId,
                    SeatNumber = s.SeatNumber,
                    IsSleeper = s.IsSleeper,
                    IsWindow = s.IsWindow
                });
        }


        // ✅ Delete a seat (only if seat belongs to your bus – can be added if needed)
        public async Task<bool> DeleteAsync(int seatId)
        {
            var seat = await _repo.GetById(seatId);
            if (seat == null)
                return false;

            var userId = int.Parse(_httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);

            if (operatorEntity == null)
                throw new Exception("BusOperator not found.");

            var bus = await _context.Buses.FindAsync(seat.BusId);

            if (bus == null || bus.OperatorId != operatorEntity.OperatorId)
                throw new UnauthorizedAccessException("You can only delete seats from your own bus.");
            var deleted = await _repo.Delete(seatId);
            return deleted != null;
        }
    }
}
