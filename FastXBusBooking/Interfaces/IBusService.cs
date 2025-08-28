using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;

namespace FastXBusBooking.Interfaces
{
    public interface IBusService
    {
        Task<IEnumerable<BusResponseDto>> GetAllAsync();
        Task<BusResponseDto> GetByIdAsync(int id);
        Task<BusResponseDto> AddAsync(BusRequestDto dto);
        Task<BusResponseDto> UpdateAsync(int id, BusRequestDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<AmenityMaster>> GetAllAmenitiesAsync();
        Task<IEnumerable<AmenityMaster>> GetAmenitiesByBusIdAsync(int busId);
        Task AddAmenitiesToBusAsync(int busId, List<int> amenityIds);
        Task RemoveAmenityFromBusAsync(int busId, int amenityId);
    }
}
