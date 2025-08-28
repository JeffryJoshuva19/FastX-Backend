using System;
using System.Threading.Tasks;
using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using FastXBusBooking.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;

namespace FastXBusBooking.Tests.Services
{
    [TestFixture]
    public class PaymentServiceTests
    {
        private FastXDbContext _context;
        private Mock<IPaymentRepository> _paymentRepoMock;
        private PaymentService _service;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<FastXDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new FastXDbContext(options);
            _paymentRepoMock = new Mock<IPaymentRepository>();
            _service = new PaymentService(_paymentRepoMock.Object, _context);
        }

        [Test]
        public async Task PayAsync_ShouldProcessPayment_WhenBookingBelongsToUser()
        {
            // Arrange
            var booking = new Booking
            {
                BookingId = 1,
                UserId = 123,
                PaymentStatusId = 1,
                BookingStatusId = 0
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            var dto = new PaymentRequestDto
            {
                BookingId = 1,
                Amount = 500,
                TransactionId = "TXN123",
                PaymentMethodId = 2
            };

            _paymentRepoMock
             .Setup(r => r.AddAsync(It.IsAny<Payment>()))
             .ReturnsAsync((Payment p) => p); // Returns the same payment object


            // Act
            var result = await _service.PayAsync(dto, 123);

            // Assert
            Assert.That(result.Status, Is.EqualTo("Success"));
            Assert.That(result.PaymentId, Is.EqualTo(0));

            var updatedBooking = await _context.Bookings.FindAsync(1);
            Assert.That(updatedBooking.PaymentStatusId, Is.EqualTo(2));
            Assert.That(updatedBooking.BookingStatusId, Is.EqualTo(1));

            _paymentRepoMock.Verify(r => r.AddAsync(It.IsAny<Payment>()), Times.Once);
        }

        [Test]
        public void PayAsync_ShouldThrow_WhenBookingDoesNotBelongToUser()
        {
            // Arrange
            var booking = new Booking
            {
                BookingId = 1,
                UserId = 123
            };
            _context.Bookings.Add(booking);
            _context.SaveChanges();

            var dto = new PaymentRequestDto
            {
                BookingId = 1,
                Amount = 500,
                TransactionId = "TXN123",
                PaymentMethodId = 2
            };

            // Act + Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.PayAsync(dto, 999));
        }
        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }
    }
}
