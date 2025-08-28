using FastXBusBooking.Models;

namespace FastXBusBooking.Interfaces
{
    public interface IPaymentRepository
    {
        Task<Payment> AddAsync(Payment payment);
    }
}
