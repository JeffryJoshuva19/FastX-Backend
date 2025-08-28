using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Contexts;
using Microsoft.EntityFrameworkCore;

using System;

namespace FastXBusBooking.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly FastXDbContext _context;

        public BookingRepository(FastXDbContext context) => _context = context;

        public async Task<Booking> AddAsync(Booking booking)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<List<BookingDetail>> AddDetailsAsync(List<BookingDetail> details)
        {
            _context.BookingDetails.AddRange(details);
            await _context.SaveChangesAsync();
            return details;
        }

        public async Task<Booking> GetByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.BookingStatus)
                .Include(b => b.PaymentStatus)
                .Include(b => b.BookingDetails)
                .FirstOrDefaultAsync(b => b.BookingId == id);
        }
        public async Task UpdateAsync(Booking booking)
        {
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
        }
    }


    
}
