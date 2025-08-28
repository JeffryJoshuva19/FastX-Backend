using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System;

namespace FastXBusBooking.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly FastXDbContext _context;

        public BookingService(IBookingRepository bookingRepo, FastXDbContext context)
        {
            _bookingRepo = bookingRepo;
            _context = context;
        }

        public async Task<BookingResponseDto> BookAsync(BookingRequestDto dto, int userId)
        {
            foreach (var seatId in dto.SeatIds)
            {
                bool isSeatAlreadyBooked = await _context.BookingDetails
                    .Include(bd => bd.Booking)
                    .AnyAsync(bd => bd.SeatId == seatId && bd.Booking.ScheduleId == dto.ScheduleId && bd.Booking.BookingStatusId != 2 );

                if (isSeatAlreadyBooked)
                {
                    throw new Exception($"Seat with ID {seatId} is already booked for this schedule.");
                }
            }
            var schedule = await _context.Schedules.FindAsync(dto.ScheduleId);
            if (schedule == null) throw new Exception("Invalid schedule");

            var totalAmount = dto.SeatIds.Count * schedule.Fare;

            var booking = new Booking
            {
                UserId = userId,
                ScheduleId = dto.ScheduleId,
                BookingDate = DateTime.Now,
                TotalAmount = totalAmount,
                BookingStatusId = 3, // Pending
                PaymentStatusId = 1, // Not Paid
                PaymentMethodId = dto.PaymentMethodId
            };

            var addedBooking = await _bookingRepo.AddAsync(booking);

            var details = dto.SeatIds.Select(id => new BookingDetail
            {
                BookingId = addedBooking.BookingId,
                SeatId = id,
                Price = schedule.Fare,
                PassengerType = "Adult"
            }).ToList();

            await _bookingRepo.AddDetailsAsync(details);

            return new BookingResponseDto
            {
                BookingId = addedBooking.BookingId,
                UserId = addedBooking.UserId,
                ScheduleId = addedBooking.ScheduleId,
                SeatIds = dto.SeatIds,
                TotalAmount = addedBooking.TotalAmount,
                BookingStatus = "Pending",
                PaymentStatus = "Not Paid"
            };
        }

        public async Task<List<BookingResponseDto>> GetBookingsByUserIdAsync(int userId)
        {
            var bookings = await _context.Bookings
                .Where(b => b.UserId == userId)
                .Include(b => b.BookingDetails)
                .ToListAsync();

            return bookings.Select(b => new BookingResponseDto
            {
                BookingId = b.BookingId,
                UserId = b.UserId,
                ScheduleId = b.ScheduleId,
                TotalAmount = b.TotalAmount,
                SeatIds = b.BookingDetails.Select(d => d.SeatId).ToList(),
                BookingStatus = b.BookingStatusId == 2 ? "Cancelled" : "Booked",
                PaymentStatus = b.PaymentStatusId == 2 ? "Paid" : "Pending"
            }).ToList();
        }

        public async Task<bool> CancelBookingAsync(int bookingId, int userId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.BookingId == bookingId && b.UserId == userId);

            if (booking == null)
                throw new Exception("Booking not found or you do not have permission.");

            if (booking.BookingStatusId == 2)
                throw new Exception("Booking is already cancelled.");

            // Create cancellation record
            var cancellation = new BookingCancellation
            {
                BookingId = bookingId,
                CancelledDate = DateTime.Now,
                RefundAmount = booking.TotalAmount * 0.8, // 80% refund rule
                RefundStatus = "Pending"
            };
            _context.BookingCancellations.Add(cancellation);

            // Update booking status
            booking.BookingStatusId = 2; // Cancelled
            await _bookingRepo.UpdateAsync(booking);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PaginatedResponeDto<BookingResponseDto>> GetBookingsAsync(int pageNumber, int pageSize)
        {
            var query = _context.Bookings
                        .Include(b => b.Schedule)
                        .Include(b => b.User)
                        .AsQueryable();

            var totalCount = await query.CountAsync();

            var bookings = await query
                            .OrderByDescending(b => b.BookingDate)  // or any sorting you want
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .Select(b => new BookingResponseDto
                            {
                                BookingId = b.BookingId,
                                UserId = b.User.UserId,
                                ScheduleId = b.ScheduleId,
                                BookingDateTime = b.BookingDate,
                                TotalAmount = b.TotalAmount,
                                BookingStatus = b.BookingStatus.StatusName
                            })
                            .ToListAsync();

            return new PaginatedResponeDto<BookingResponseDto>
            {
                Items = bookings,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }


        //public async Task<List<BookingResponseDto>> GetBookingsByUserIdAsync(int userId)
        //{
        //    var bookings = await _context.Bookings
        //        .Where(b => b.UserId == userId)
        //        .Include(b => b.BookingDetails)
        //            //.ThenInclude(bd => bd.Seats) // Make sure your BookingDetail has navigation property: public Seat Seats { get; set; }
        //        .Include(b => b.Payment)
        //            .ThenInclude(p => p.PaymentMethod)
        //        .ToListAsync();

        //    var result = bookings.Select(b => new BookingResponseDto
        //    {
        //        BookingId = b.BookingId,
        //        BookingDateTime = b.BookingDate,
        //        TotalAmount = b.TotalAmount,
        //        ScheduleId = b.ScheduleId,

        //        //Seat = b.BookingDetails.Select(d => new SeatDto
        //        //{
        //        //    SeatId = d.SeatId,
        //        //    SeatNumber = d.Seats.SeatNumber,
        //        //    PassengerType = d.PassengerType,
        //        //    Price = d.Price
        //        //}).ToList(),

        //        Payment = b.Payment == null ? null : new PaymentResponseDto
        //        {
        //            PaymentId = b.Payment.PaymentId,
        //            TransactionId = b.Payment.TransactionId,
        //            PaymentMethod = b.Payment.PaymentMethod?.MethodName,
        //            PaymentDateTime = b.Payment.PaymentDate,
        //            AmountPaid = b.Payment.Amount
        //        }
        //    }).ToList();

        //    return result;
        //}


    }
}
