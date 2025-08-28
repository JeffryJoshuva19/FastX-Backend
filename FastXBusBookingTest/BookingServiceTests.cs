using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using FastXBusBooking.Repositories;
using FastXBusBooking.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FastXBusBooking.Tests.Services
{
    public class BookingServiceTests
    {
        private Mock<IBookingRepository> _bookingRepoMock;
        private FastXDbContext _context;
        private BookingService _bookingService;
        private BookingRepository _bookingRepository;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<FastXDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new FastXDbContext(options);

            // Seed a Schedule with Fare = 100 for booking tests
            _context.Schedules.Add(new Schedule
            {
                ScheduleId = 1,
                Fare = 100.00
            });
            _context.SaveChanges();

            _bookingRepoMock = new Mock<IBookingRepository>();

            // Setup AddAsync to simulate adding and returning booking with ID
            _bookingRepoMock.Setup(r => r.AddAsync(It.IsAny<Booking>()))
                .ReturnsAsync((Booking b) => {
                    b.BookingId = 123;
                    return b;
                });

            // Setup AddDetailsAsync to complete normally
            _bookingRepoMock.Setup(r => r.AddDetailsAsync(It.IsAny<List<BookingDetail>>()))
     .ReturnsAsync((List<BookingDetail> details) => details);


            // Setup UpdateAsync to complete normally
            _bookingRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>()))
                .Returns(Task.CompletedTask);

            _bookingService = new BookingService(_bookingRepoMock.Object, _context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task BookAsync_ShouldReturnBookingResponse_WhenSeatsAreAvailable()
        {
            // Arrange
            var bookingRequest = new BookingRequestDto
            {
                ScheduleId = 1,
                SeatIds = new List<int> { 1, 2 },
                PaymentMethodId = 1
            };
            int userId = 10;

            // Act
            var result = await _bookingService.BookAsync(bookingRequest, userId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(123, result.BookingId);
            Assert.AreEqual(userId, result.UserId);
            Assert.AreEqual(1, result.ScheduleId);
            Assert.AreEqual(2 * 100m, result.TotalAmount); // 2 seats * fare 100
            Assert.AreEqual(2, result.SeatIds.Count);
            Assert.AreEqual("Pending", result.BookingStatus);
            Assert.AreEqual("Not Paid", result.PaymentStatus);

            _bookingRepoMock.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Once);
            _bookingRepoMock.Verify(r => r.AddDetailsAsync(It.IsAny<List<BookingDetail>>()), Times.Once);
        }

        [Test]
        public async Task BookAsync_ShouldThrowException_WhenSeatAlreadyBooked()
        {
            // Arrange
            var bookingRequest = new BookingRequestDto
            {
                ScheduleId = 1,
                SeatIds = new List<int> { 1 }
            };
            int userId = 10;

            var booking = new Booking
            {
                BookingId = 555,
                ScheduleId = 1,
                BookingStatusId = 1 // Booked (not cancelled)
            };
            _context.Bookings.Add(booking);

            var bookingDetail = new BookingDetail
            {
                BookingDetailId = 1,
                BookingId = 555,
                SeatId = 1,
                PassengerType = "Adult",
                Booking = booking
            };
            _context.BookingDetails.Add(bookingDetail);

            await _context.SaveChangesAsync();

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await _bookingService.BookAsync(bookingRequest, userId));
            Assert.That(ex.Message, Is.EqualTo("Seat with ID 1 is already booked for this schedule."));
        }


        [Test]
        public async Task GetBookingsByUserIdAsync_ShouldReturnBookings()
        {
            // Arrange
            var booking = new Booking
            {
                BookingId = 200,
                UserId = 10,
                ScheduleId = 1,
                TotalAmount = 200,
               
                BookingStatusId = 1, // Booked
                PaymentStatusId = 2 // Paid
            };
            _context.Bookings.Add(booking);
            _context.BookingDetails.Add(new BookingDetail { BookingDetailId = 10, BookingId = 200, SeatId = 5 ,PassengerType = "Adult"});
            _context.SaveChanges();

            // Act
            var result = await _bookingService.GetBookingsByUserIdAsync(10);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(200, result[0].BookingId);
            Assert.AreEqual(10, result[0].UserId);
            Assert.AreEqual("Booked", result[0].BookingStatus);
            Assert.AreEqual("Paid", result[0].PaymentStatus);
            Assert.AreEqual(1, result[0].SeatIds.Count);
        }

        [Test]
        public async Task CancelBookingAsync_ShouldCancelBookingSuccessfully()
        {
            // Arrange
            var booking = new Booking
            {
                BookingId = 300,
                UserId = 10,
                TotalAmount = 1000,
                BookingStatusId = 1 // Not cancelled
            };
            _context.Bookings.Add(booking);
            _context.SaveChanges();

            // Act
            var result = await _bookingService.CancelBookingAsync(300, 10);

            // Assert
            Assert.IsTrue(result);

            var updatedBooking = await _context.Bookings.FindAsync(300);
            Assert.AreEqual(2, updatedBooking.BookingStatusId); // Cancelled

            var cancellation = await _context.BookingCancellations.FirstOrDefaultAsync(c => c.BookingId == 300);
            Assert.IsNotNull(cancellation);
            Assert.AreEqual(1000 * 0.8, cancellation.RefundAmount);
        }

        [Test]
        public async Task GetBookingsAsync_ShouldReturnPaginatedResult()
        {
            // Arrange
            var status = new BookingStatusMaster { StatusId = 1, StatusName = "Booked" };

            for (int i = 1; i <= 15; i++)
            {
                _context.Bookings.Add(new Booking
                {
                    BookingId = i,
                    BookingDate = DateTime.Now.AddDays(-i),
                    User = new User
                    {
                        UserId = i,
                        Name = $"User {i}",
                        Email = $"user{i}@test.com",
                        Gender = "Male",
                        PhoneNumber = "1234567890",
                        Address = "Test Address",
                        PasswordHash = "hashedpass"
                    },
                    UserId = i,
                    ScheduleId = 1,
                    TotalAmount = 100 * i,
                    BookingStatus = status
                });
            }
            await _context.SaveChangesAsync();

            // Act
            var page1 = await _bookingService.GetBookingsAsync(1, 10);
            var page2 = await _bookingService.GetBookingsAsync(2, 10);

            // Assert page 1
            Assert.AreEqual(10, page1.Items.Count());
            Assert.AreEqual(15, page1.TotalCount);
            Assert.AreEqual(1, page1.PageNumber);
            Assert.AreEqual(10, page1.PageSize);

            // Assert page 2
            Assert.AreEqual(5, page2.Items.Count());
            Assert.AreEqual(15, page2.TotalCount);
            Assert.AreEqual(2, page2.PageNumber);
            Assert.AreEqual(10, page2.PageSize);
        }


    }
}
