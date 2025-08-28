using System;
using System.Security.Claims;
using System.Threading.Tasks;
using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;

namespace FastXBusBooking.Tests 
{
    public class BusServiceTests
    {
        private FastXDbContext _dbContext;
        private Mock<IRepository<int, Bus>> _busRepoMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private BusService _busService;

        [SetUp]
        public void Setup()
        {
            // Setup in-memory EF Core context
            var options = new DbContextOptionsBuilder<FastXDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            _dbContext = new FastXDbContext(options);

            // Seed required BusTypeMaster
            var busType = new BusTypeMaster { BusTypeId = 1, TypeName = "AC Sleeper" };
            _dbContext.BusTypeMasters.Add(busType);

            // Seed BusOperator (linked to logged-in user)
            var operatorEntity = new BusOperator
            {
                OperatorId = 1,
                UserId = 10,
                OperatorName = "Test Operator",
                Address = "Somewhere",
                ContactNumber = "1234567890",
                Email = "test@operator.com",
                PasswordHash = "hashedpass",
                Status = "Active"
            };
            _dbContext.BusOperators.Add(operatorEntity);
            _dbContext.SaveChanges();

            // Mock Bus Repository
            _busRepoMock = new Mock<IRepository<int, Bus>>();
            _busRepoMock.Setup(r => r.Add(It.IsAny<Bus>()))
                .ReturnsAsync((Bus b) =>
                {
                    b.BusId = 99; // Simulate DB-generated ID
                    return b;
                });

            // Mock HttpContextAccessor
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "10"), // Matches seeded BusOperator.UserId
                new Claim(ClaimTypes.Role, "2") // BusOperator role
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _httpContextAccessorMock.Setup(h => h.HttpContext.User).Returns(claimsPrincipal);

            // Create BusService instance
            _busService = new BusService(
                _busRepoMock.Object,
                _dbContext,
                _httpContextAccessorMock.Object
            );
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task AddAsync_ShouldAddBus_WhenUserIsBusOperator()
        {
            // Arrange
            var request = new BusRequestDto
            {
                BusName = "Test Bus",
                BusNumber = "TN01AB1234",
                BusTypeId = 1,
                TotalSeats = 40,
                IsActive = true
            };

            // Act
            var result = await _busService.AddAsync(request);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Test Bus", result.BusName);
            Assert.AreEqual("TN01AB1234", result.BusNumber);
            Assert.AreEqual(1, result.BusTypeId);
            Assert.AreEqual(1, result.OperatorId);
            Assert.AreEqual("Test Operator", result.OperatorName);
        }
        [Test]
        public void AddAsync_ShouldThrowException_WhenUserIsNotBusOperator()
        {
            // Arrange - user with wrong role (e.g., passenger role 3)
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, "20"), // Not matching any BusOperator
        new Claim(ClaimTypes.Role, "3")
    };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _httpContextAccessorMock.Setup(h => h.HttpContext.User).Returns(claimsPrincipal);

            var request = new BusRequestDto
            {
                BusName = "Fail Bus",
                BusNumber = "TN01FAIL",
                BusTypeId = 1,
                TotalSeats = 30,
                IsActive = true
            };

            // Act & Assert
            var ex = Assert.ThrowsAsync<UnauthorizedAccessException>(async () =>
                await _busService.AddAsync(request)
            );

            Assert.That(ex.Message, Does.Contain("Only BusOperators can add buses."));
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnBus_WhenBusExists()
        {
            // Arrange
            var bus = new Bus
            {
                BusId = 50,
                BusName = "Existing Bus",
                BusNumber = "TN01EXIST",
                BusTypeId = 1,
                OperatorId = 1
            };
            _dbContext.Buses.Add(bus);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _busService.GetByIdAsync(50);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Existing Bus", result.BusName);
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenBusDoesNotExist()
        {
            // Act
            var result = await _busService.GetByIdAsync(999);

            // Assert
            Assert.IsNull(result);
        }

        //[Test]
        //public async Task GetAllByOperatorAsync_ShouldReturnBuses_WhenOperatorHasBuses()
        //{
        //    // Arrange
        //    _dbContext.Buses.Add(new Bus
        //    {
        //        BusId = 101,
        //        BusName = "Op Bus 1",
        //        BusNumber = "TN01OP1",
        //        BusTypeId = 1,
        //        OperatorId = 1
        //    });
        //    _dbContext.Buses.Add(new Bus
        //    {
        //        BusId = 102,
        //        BusName = "Op Bus 2",
        //        BusNumber = "TN01OP2",
        //        BusTypeId = 1,
        //        OperatorId = 1
        //    });
        //    await _dbContext.SaveChangesAsync();

        //    // Act
        //    var result = await _busService.GetAllAsync();

        //    // Assert
        //    Assert.That(result, Has.Count.EqualTo(2));
        //}
        [Test]
        public async Task DeleteAsync_ShouldSetIsActiveFalse_WhenBusBelongsToLoggedInOperator()
        {
            // Arrange
            var operatorId = 1;
            var userId = 10;

            // Reuse existing BusOperator seeded in Setup()
            var busOperator = await _dbContext.BusOperators.FirstOrDefaultAsync(o => o.UserId == userId);
            if (busOperator == null)
            {
                busOperator = new BusOperator
                {
                    OperatorId = operatorId,
                    UserId = userId,
                    OperatorName = "Test Operator",
                    Status = "Approved"
                };
                _dbContext.BusOperators.Add(busOperator);
                await _dbContext.SaveChangesAsync();
            }

            // Add a Bus for this operator using the existing OperatorId
            var bus = new Bus
            {
                BusId = 200,
                BusName = "Delete Bus",
                BusNumber = "TN01DEL",
                BusTypeId = 1,
                OperatorId = busOperator.OperatorId, // Reuse seeded OperatorId here
                IsActive = true
            };
            _dbContext.Buses.Add(bus);
            await _dbContext.SaveChangesAsync();

            // Mock user context to match BusOperator's UserId and Role
            _httpContextAccessorMock
                .Setup(h => h.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier))
                .Returns(new Claim(ClaimTypes.NameIdentifier, userId.ToString()));

            _httpContextAccessorMock
                .Setup(h => h.HttpContext.User.FindFirst(ClaimTypes.Role))
                .Returns(new Claim(ClaimTypes.Role, "2")); // BusOperator role

            // Mock repository Update method to simulate successful update
            _busRepoMock.Setup(r => r.Update(bus.BusId, It.IsAny<Bus>()))
                .ReturnsAsync(bus);

            // Act
            var result = await _busService.DeleteAsync(bus.BusId);

            // Assert
            Assert.IsTrue(result);

            var deletedBus = await _dbContext.Buses.FindAsync(bus.BusId);
            Assert.IsFalse(deletedBus.IsActive); // Soft delete verified
        }



    }
}
