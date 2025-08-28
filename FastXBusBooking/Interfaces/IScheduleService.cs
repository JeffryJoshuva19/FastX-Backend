using FastXBusBooking.Models.DTOs;

namespace FastXBusBooking.Interfaces
{
    public interface IScheduleService
    {
        Task<ScheduleResponseDto> AddAsync(ScheduleRequestDto dto);
        Task<ScheduleResponseDto> UpdateAsync(int id, ScheduleRequestDto dto);
        Task<bool> DeleteAsync(int id);
        Task<ScheduleResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<ScheduleResponseDto>> GetAllAsync();

        Task<List<SearchResponseDto>> SearchSchedulesAsync(SearchRequestDto request);
    }

}
