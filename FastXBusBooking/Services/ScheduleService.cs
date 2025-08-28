using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FastXBusBooking.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IRepository<int, Schedule> _repository;
        private readonly FastXDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ScheduleService(IRepository<int, Schedule> repository, FastXDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ScheduleResponseDto> AddAsync(ScheduleRequestDto dto)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            var roleId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);

            if (roleId != "2")
                throw new UnauthorizedAccessException("Only BusOperators can add schedules.");

            var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);
            if (operatorEntity == null)
                throw new Exception("BusOperator not found.");

            var bus = await _context.Buses.FirstOrDefaultAsync(b => b.BusId == dto.BusId);
            if (bus == null || bus.OperatorId != operatorEntity.OperatorId)
                throw new UnauthorizedAccessException("You can only schedule your own buses.");

            if (dto.ArrivalDateTime <= dto.DepartureDateTime)
                throw new Exception("Arrival time must be after departure time.");

            var schedule = new Schedule
            {
                BusId = dto.BusId,
                RouteId = dto.RouteId,
                DepartureDateTime = dto.DepartureDateTime,
                ArrivalDateTime = dto.ArrivalDateTime,
                Fare = dto.Fare,
                AvailableSeats = dto.AvailableSeats
            };

            var added = await _repository.Add(schedule);

            return new ScheduleResponseDto
            {
                ScheduleId = added.ScheduleId,
                BusId = added.BusId,
                RouteId = added.RouteId,
                DepartureDateTime = added.DepartureDateTime,
                ArrivalDateTime = added.ArrivalDateTime,
                Fare = added.Fare,
                AvailableSeats = added.AvailableSeats
            };
        }

        public async Task<ScheduleResponseDto> UpdateAsync(int id, ScheduleRequestDto dto)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            var roleId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);

            if (roleId != "2")
                throw new UnauthorizedAccessException("Only BusOperators can update schedules.");

            var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);
            if (operatorEntity == null)
                throw new Exception("BusOperator not found.");

            var bus = await _context.Buses.FirstOrDefaultAsync(b => b.BusId == dto.BusId);
            if (bus == null || bus.OperatorId != operatorEntity.OperatorId)
                throw new UnauthorizedAccessException("You can only update schedules for your own buses.");

            if (dto.ArrivalDateTime <= dto.DepartureDateTime)
                throw new Exception("Arrival time must be after departure time.");

            var schedule = new Schedule
            {
                ScheduleId = id,
                BusId = dto.BusId,
                RouteId = dto.RouteId,
                DepartureDateTime = dto.DepartureDateTime,
                ArrivalDateTime = dto.ArrivalDateTime,
                Fare = dto.Fare,
                AvailableSeats = dto.AvailableSeats
            };

            var updated = await _repository.Update(id, schedule);

            return new ScheduleResponseDto
            {
                ScheduleId = updated.ScheduleId,
                BusId = updated.BusId,
                RouteId = updated.RouteId,
                DepartureDateTime = updated.DepartureDateTime,
                ArrivalDateTime = updated.ArrivalDateTime,
                Fare = updated.Fare,
                AvailableSeats = updated.AvailableSeats
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            var roleId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);

            if (roleId != "2")
                throw new UnauthorizedAccessException("Only BusOperators can delete schedules.");

            var schedule = await _context.Schedules.FirstOrDefaultAsync(s => s.ScheduleId == id);
            if (schedule == null)
                return false;

            var bus = await _context.Buses.FirstOrDefaultAsync(b => b.BusId == schedule.BusId);
            var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);

            if (bus?.OperatorId != operatorEntity?.OperatorId)
                throw new UnauthorizedAccessException("You can only delete schedules for your own buses.");

            var result = await _repository.Delete(id);
            return result != null;
        }

        public async Task<ScheduleResponseDto> GetByIdAsync(int id)
        {
            var schedule = await _context.Schedules
                .Include(s => s.Bus)
                .FirstOrDefaultAsync(s => s.ScheduleId == id);

            if (schedule == null)
                return null;

            var userId = int.Parse(_httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            var roleId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);

            if (roleId == "2") // BusOperator
            {
                var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);
                if (schedule.Bus.OperatorId != operatorEntity.OperatorId)
                    throw new UnauthorizedAccessException("You can only view your own schedules.");
            }

            return new ScheduleResponseDto
            {
                ScheduleId = schedule.ScheduleId,
                BusId = schedule.BusId,
                RouteId = schedule.RouteId,
                DepartureDateTime = schedule.DepartureDateTime,
                ArrivalDateTime = schedule.ArrivalDateTime,
                Fare = schedule.Fare,
                AvailableSeats = schedule.AvailableSeats
            };
        }

        public async Task<IEnumerable<ScheduleResponseDto>> GetAllAsync()
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            var roleId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);

            IQueryable<Schedule> schedulesQuery = _context.Schedules.Include(s => s.Bus);

            if (roleId == "2")
            {
                var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);
                if (operatorEntity != null)
                {
                    schedulesQuery = schedulesQuery.Where(s => s.Bus.OperatorId == operatorEntity.OperatorId);
                }
            }

            var schedules = await schedulesQuery.ToListAsync();

            return schedules.Select(s => new ScheduleResponseDto
            {
                ScheduleId = s.ScheduleId,
                BusId = s.BusId,
                RouteId = s.RouteId,
                DepartureDateTime = s.DepartureDateTime,
                ArrivalDateTime = s.ArrivalDateTime,
                Fare = s.Fare,
                AvailableSeats = s.AvailableSeats
            });
        }

        public async Task<List<SearchResponseDto>> SearchSchedulesAsync(SearchRequestDto request)
        {
            var schedules = await _context.Schedules
            .Include(s => s.Route)
                .ThenInclude(r => r.Origin)
            .Include(s => s.Route)
                .ThenInclude(r => r.Destination)
            .Where(s =>
                s.Route.Origin.CityName.ToLower() == request.origin.ToLower() &&
                s.Route.Destination.CityName.ToLower() == request.Destination.ToLower() &&
                s.DepartureDateTime.Date == request.TravelDate.Date)
                .Select(s => new SearchResponseDto
                {
                    ScheduleId = s.ScheduleId,
                    BusName = s.Bus.BusName,
                    BusType = s.Bus.BusType.TypeName,
                    DepartureDateTime = s.DepartureDateTime,
                    ArrivalDateTime = s.ArrivalDateTime,
                    Fare = s.Fare,
                    AvailableSeats = s.AvailableSeats
                })
                .ToListAsync();

            return schedules;
        }



    }
}
