using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using System;

namespace FastXBusBooking.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly FastXDbContext _context;

        public PaymentRepository(FastXDbContext context) => _context = context;

        public async Task<Payment> AddAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }
    }
}
