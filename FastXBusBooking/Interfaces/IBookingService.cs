using FastXBusBooking.Models.DTOs;

namespace FastXBusBooking.Interfaces
{
    public interface IBookingService
    {
        Task<BookingResponseDto> BookAsync(BookingRequestDto dto, int userId);
        Task<List<BookingResponseDto>> GetBookingsByUserIdAsync(int userId);
        Task<bool> CancelBookingAsync(int bookingId, int userId);

        Task<PaginatedResponeDto<BookingResponseDto>> GetBookingsAsync(int pageNumber, int pageSize);

        //Task<List<BookingResponseDto>> GetBookingsByUserIdAsync(int userId);

    }
}
