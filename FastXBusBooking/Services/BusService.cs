using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class BusService : IBusService
{
    private readonly IRepository<int, Bus> _repo;
    private readonly FastXDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BusService(IRepository<int, Bus> repo, FastXDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _repo = repo;
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private int GetLoggedInUserId()
    {
        return int.Parse(_httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
    }

    private string GetLoggedInUserRole()
    {
        return _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);
    }

    public async Task<BusResponseDto> AddAsync(BusRequestDto dto)
    {
        var userId = GetLoggedInUserId();
        var roleId = GetLoggedInUserRole();

        if (roleId != "2") // RoleId 2 = BusOperator
            throw new UnauthorizedAccessException("Only BusOperators can add buses.");

        var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId)
                             ?? throw new Exception("BusOperator not found.");

        var bus = new Bus
        {
            BusNumber = dto.BusNumber,
            BusName = dto.BusName,
            BusTypeId = dto.BusTypeId,
            OperatorId = operatorEntity.OperatorId,
            TotalSeats = dto.TotalSeats,
            IsActive = dto.IsActive
        };

        var result = await _repo.Add(bus);

        return await MapToBusResponseDto(result);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var userId = GetLoggedInUserId();
        var roleId = GetLoggedInUserRole();

        if (roleId != "2")
            throw new UnauthorizedAccessException("Only BusOperators can delete buses.");

        var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId)
                             ?? throw new Exception("BusOperator not found.");

        var bus = await _context.Buses.FindAsync(id);

        if (bus == null || bus.OperatorId != operatorEntity.OperatorId)
            throw new UnauthorizedAccessException("You can only delete your own buses.");

        // Soft delete: set IsActive = false instead of deleting
        bus.IsActive = false;

        // Update the entity in the repository
        var updatedBus = await _repo.Update(id, bus);

        return updatedBus != null;
    }


    public async Task<IEnumerable<BusResponseDto>> GetAllAsync()
    {
        var userId = GetLoggedInUserId();
        var roleId = GetLoggedInUserRole();

        IQueryable<Bus> busesQuery = _context.Buses
            .Include(b => b.BusType)
            .Include(b => b.Operator);

        if (roleId == "2") // BusOperator
        {
            var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);
            if (operatorEntity != null)
            {
                busesQuery = busesQuery.Where(b => b.OperatorId == operatorEntity.OperatorId);
            }
        }

        var buses = await busesQuery.ToListAsync();

        return buses.Select(b => new BusResponseDto
        {
            BusId = b.BusId,
            BusNumber = b.BusNumber,
            BusName = b.BusName,
            BusTypeId = b.BusTypeId,
            BusTypeName = b.BusType?.TypeName,
            OperatorId = b.OperatorId,
            OperatorName = b.Operator?.OperatorName,
            TotalSeats = b.TotalSeats,
            IsActive = b.IsActive
        });
    }

    public async Task<BusResponseDto> GetByIdAsync(int id)
    {
        var userId = GetLoggedInUserId();
        var roleId = GetLoggedInUserRole();

        var bus = await _context.Buses
            .Include(b => b.BusType)
            .Include(b => b.Operator)
            .FirstOrDefaultAsync(b => b.BusId == id);

        if (bus == null)
            return null;

        if (roleId == "2")
        {
            var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);
            if (bus.OperatorId != operatorEntity?.OperatorId)
                throw new UnauthorizedAccessException("You can only view your own buses.");
        }

        return await MapToBusResponseDto(bus);
    }

    public async Task<BusResponseDto> UpdateAsync(int id, BusRequestDto dto)
    {
        var userId = GetLoggedInUserId();
        var roleId = GetLoggedInUserRole();

        if (roleId != "2")
            throw new UnauthorizedAccessException("Only BusOperators can update buses.");

        var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId)
                             ?? throw new Exception("BusOperator not found.");

        var existingBus = await _context.Buses.FirstOrDefaultAsync(b => b.BusId == id);

        if (existingBus == null)
            throw new Exception("Bus not found.");

        if (existingBus.OperatorId != operatorEntity.OperatorId)
            throw new UnauthorizedAccessException("You can only update your own buses.");

        existingBus.BusNumber = dto.BusNumber;
        existingBus.BusName = dto.BusName;
        existingBus.BusTypeId = dto.BusTypeId;
        existingBus.TotalSeats = dto.TotalSeats;
        existingBus.IsActive = dto.IsActive;

        var updated = await _repo.Update(id, existingBus);

        return await MapToBusResponseDto(updated);
    }

    private async Task<BusResponseDto> MapToBusResponseDto(Bus bus)
    {
        var busTypeName = await _context.BusTypeMasters
                            .Where(bt => bt.BusTypeId == bus.BusTypeId)
                            .Select(bt => bt.TypeName)
                            .FirstOrDefaultAsync();

        var operatorName = await _context.BusOperators
                            .Where(o => o.OperatorId == bus.OperatorId)
                            .Select(o => o.OperatorName)
                            .FirstOrDefaultAsync();

        return new BusResponseDto
        {
            BusId = bus.BusId,
            BusNumber = bus.BusNumber,
            BusName = bus.BusName,
            BusTypeId = bus.BusTypeId,
            BusTypeName = busTypeName,
            OperatorId = bus.OperatorId,
            OperatorName = operatorName,
            TotalSeats = bus.TotalSeats,
            IsActive = bus.IsActive
        };
    }

        public async Task<IEnumerable<AmenityMaster>> GetAllAmenitiesAsync()
    {
        return await _context.AmenityMasters.Where(a => a.IsActive).ToListAsync();
    }

    public async Task<IEnumerable<AmenityMaster>> GetAmenitiesByBusIdAsync(int busId)
    {
        var amenities = await _context.BusAmenities
            .Include(ba => ba.Amenity)
            .Where(ba => ba.BusId == busId && ba.Amenity.IsActive)
            .Select(ba => ba.Amenity)
            .ToListAsync();

        return amenities;
    }

    public async Task AddAmenitiesToBusAsync(int busId, List<int> amenityIds)
    {
        var userId = GetLoggedInUserId();
        var roleId = GetLoggedInUserRole();

        if (roleId != "2")
            throw new UnauthorizedAccessException("Only BusOperators can add amenities.");

        var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId)
                             ?? throw new Exception("BusOperator not found.");

        var bus = await _context.Buses.FirstOrDefaultAsync(b => b.BusId == busId);

        if (bus == null || bus.OperatorId != operatorEntity.OperatorId)
            throw new UnauthorizedAccessException("You can only manage amenities for your own buses.");

        // Remove duplicates & only add new amenities that are not already added
        var existingAmenityIds = await _context.BusAmenities
                                    .Where(ba => ba.BusId == busId)
                                    .Select(ba => ba.AmenityId)
                                    .ToListAsync();

        var newAmenityIds = amenityIds.Except(existingAmenityIds);

        foreach (var amenityId in newAmenityIds)
        {
            _context.BusAmenities.Add(new BusAmenity
            {
                BusId = busId,
                AmenityId = amenityId
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task RemoveAmenityFromBusAsync(int busId, int amenityId)
    {
        var userId = GetLoggedInUserId();
        var roleId = GetLoggedInUserRole();

        if (roleId != "2")
            throw new UnauthorizedAccessException("Only BusOperators can remove amenities.");

        var operatorEntity = await _context.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId)
                             ?? throw new Exception("BusOperator not found.");

        var bus = await _context.Buses.FirstOrDefaultAsync(b => b.BusId == busId);

        if (bus == null || bus.OperatorId != operatorEntity.OperatorId)
            throw new UnauthorizedAccessException("You can only manage amenities for your own buses.");

        var busAmenity = await _context.BusAmenities
            .FirstOrDefaultAsync(ba => ba.BusId == busId && ba.AmenityId == amenityId);

        if (busAmenity != null)
        {
            _context.BusAmenities.Remove(busAmenity);
            await _context.SaveChangesAsync();
        }
    }


}

