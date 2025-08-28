using FastXBusBooking.Models;

namespace FastXBusBooking.Interfaces
{
    public interface IBookingRepository
    {
        Task<Booking> AddAsync(Booking booking);
        Task<List<BookingDetail>> AddDetailsAsync(List<BookingDetail> details);
        Task<Booking> GetByIdAsync(int id);
        Task UpdateAsync(Booking booking);


    }
}
