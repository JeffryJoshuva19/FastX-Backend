using FastXBusBooking.Models.DTOs;

namespace FastXBusBooking.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> PayAsync(PaymentRequestDto dto, int userId);
    }
}
