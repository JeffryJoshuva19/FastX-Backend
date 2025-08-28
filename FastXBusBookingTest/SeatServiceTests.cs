using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using FastXBusBooking.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FastXBusBooking.Tests.Services
{
    [TestFixture]
    public class SeatServiceTests
    {
        private Mock<IRepository<int, Seat>> _seatRepoMock;
        private FastXDbContext _dbContext;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private SeatService _seatService;

        private int _userId = 101;
        private int _operatorId = 501;
        private int _busId = 301;

        [SetUp]
        public void Setup()
        {
            // Mock repository
            _seatRepoMock = new Mock<IRepository<int, Seat>>();

            // In-memory DB
            var options = new DbContextOptionsBuilder<FastXDbContext>()
                .UseInMemoryDatabase(databaseName: "SeatServiceTestDB")
                .Options;
            _dbContext = new FastXDbContext(options);

            // Clear and seed data
            _dbContext.Database.EnsureDeleted();
            _dbContext.Database.EnsureCreated();
            _dbContext.BusOperators.Add(new BusOperator
            {
                OperatorId = _operatorId,
                UserId = _userId,
                Status = "Active",
                Address = "123 Test Street",
                ContactNumber = "9999999999",
                Email = "test@bus.com",
                OperatorName = "Test Operator",
                PasswordHash = "hashedpassword" // any dummy string works for tests
            });

            //_dbContext.BusOperators.Add(new BusOperator
            //{
            //    OperatorId = _operatorId,
            //    UserId = _userId,
            //    Status = "Active"
            //});

            _dbContext.Buses.Add(new Bus
            {
                BusId = _busId,
                OperatorId = _operatorId,
                BusName = "Test Bus",
                BusNumber = "TN 07 6545"
            });

            _dbContext.SaveChanges();

            // Mock HttpContext with claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, _userId.ToString())
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _httpContextAccessorMock.Setup(x => x.HttpContext.User).Returns(claimsPrincipal);

            _seatService = new SeatService(_seatRepoMock.Object, _dbContext, _httpContextAccessorMock.Object);
        }

        [Test]
        public async Task AddAsync_ShouldAddSeat_WhenBusBelongsToOperator()
        {
            // Arrange
            var dto = new SeatRequestDto
            {
                BusId = _busId,
                SeatNumber = "A1",
                IsSleeper = true,
                IsWindow = false
            };
            _seatRepoMock.Setup(r => r.Add(It.IsAny<Seat>())).ReturnsAsync((Seat s) =>
            {
                s.SeatId = 1;
                return s;
            });

            // Act
            var result = await _seatService.AddAsync(dto);

            // Assert
            Assert.AreEqual("A1", result.SeatNumber);
            Assert.AreEqual(_busId, result.BusId);
            _seatRepoMock.Verify(r => r.Add(It.IsAny<Seat>()), Times.Once);
        }

        [Test]
        public void AddAsync_ShouldThrow_WhenBusNotOwnedByOperator()
        {
            // Arrange
            var otherBus = new Bus
            {
                BusId = 999,
                OperatorId = 999,
                BusName = "Other Bus",
                BusNumber = "OB-123"
            }; 
            _dbContext.Buses.Add(otherBus);
            _dbContext.SaveChanges();

            var dto = new SeatRequestDto
            {
                BusId = 999,
                SeatNumber = "A1",
                IsSleeper = true,
                IsWindow = false
            };

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(async () =>
                await _seatService.AddAsync(dto));
        }

        [Test]
        public async Task AddBulkAsync_ShouldAddMultipleSeats_WhenValid()
        {
            // Arrange
            var seatDtos = new List<SeatRequestDto>
            {
                new SeatRequestDto { BusId = _busId, SeatNumber = "B1", IsSleeper = false, IsWindow = true },
                new SeatRequestDto { BusId = _busId, SeatNumber = "B2", IsSleeper = false, IsWindow = false }
            };
            _seatRepoMock.Setup(r => r.Add(It.IsAny<Seat>())).ReturnsAsync((Seat s) =>
            {
                s.SeatId = new Random().Next(1, 100);
                return s;
            });

            // Act
            var result = await _seatService.AddBulkAsync(seatDtos);

            // Assert
            Assert.AreEqual(2, result.Count());
            _seatRepoMock.Verify(r => r.Add(It.IsAny<Seat>()), Times.Exactly(2));
        }

        [Test]
        public async Task GetByBusIdAsync_ShouldReturnSeats_WhenOwnedByOperator()
        {
            // Arrange
            var seats = new List<Seat>
            {
                new Seat { SeatId = 1, BusId = _busId, SeatNumber = "C1", IsSleeper = true, IsWindow = false },
                new Seat { SeatId = 2, BusId = _busId, SeatNumber = "C2", IsSleeper = false, IsWindow = true }
            };
            _seatRepoMock.Setup(r => r.GetAll()).ReturnsAsync(seats);

            // Act
            var result = await _seatService.GetByBusIdAsync(_busId);

            // Assert
            Assert.AreEqual(2, result.Count());
        }

        [Test]
        public async Task DeleteAsync_ShouldDeleteSeat_WhenOwnedByOperator()
        {
            // Arrange
            var seat = new Seat { SeatId = 10, BusId = _busId, SeatNumber = "D1" };
            _seatRepoMock.Setup(r => r.GetById(10)).ReturnsAsync(seat);
            _seatRepoMock.Setup(r => r.Delete(10)).ReturnsAsync(seat);

            // Act
            var result = await _seatService.DeleteAsync(10);

            // Assert
            Assert.IsTrue(result);
            _seatRepoMock.Verify(r => r.Delete(10), Times.Once);
        }

        [Test]
        public async Task DeleteAsync_ShouldReturnFalse_WhenSeatNotFound()
        {
            // Arrange
            _seatRepoMock.Setup(r => r.GetById(999)).ReturnsAsync((Seat)null);

            // Act
            var result = await _seatService.DeleteAsync(999);

            // Assert
            Assert.IsFalse(result);
        }
        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }
    }
}
