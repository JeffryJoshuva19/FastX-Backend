using FastXBusBooking.Models.DTOs;

public interface ISeatService
{
    Task<SeatResponseDto> AddAsync(SeatRequestDto dto);
    Task<IEnumerable<SeatResponseDto>> AddBulkAsync(List<SeatRequestDto> dtoList);

    Task<IEnumerable<SeatResponseDto>> GetByBusIdAsync(int busId);
    Task<bool> DeleteAsync(int seatId);
}
