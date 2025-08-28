using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using System;

namespace FastXBusBooking.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly FastXDbContext _context;

        public PaymentService(IPaymentRepository paymentRepo, FastXDbContext context)
        {
            _paymentRepo = paymentRepo;
            _context = context;
        }

        public async Task<PaymentResponseDto> PayAsync(PaymentRequestDto dto, int userId)
        {
            var booking = await _context.Bookings.FindAsync(dto.BookingId);
            if (booking == null || booking.UserId != userId)
                throw new UnauthorizedAccessException("Invalid booking.");

            var payment = new Payment
            {
                BookingId = dto.BookingId,
                Amount = dto.Amount,
                TransactionId = dto.TransactionId,
                PaymentDate = DateTime.Now,
                PaymentMethodId = dto.PaymentMethodId,
                PaymentStatusId = 2 // Paid
            };

            await _paymentRepo.AddAsync(payment);

            // Update booking status
            booking.PaymentStatusId = 2; // Paid
            booking.BookingStatusId = 1; // Confirmed
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();

            return new PaymentResponseDto
            {
                PaymentId = payment.PaymentId,
                Status = "Success"
            };
        }
    }
}
