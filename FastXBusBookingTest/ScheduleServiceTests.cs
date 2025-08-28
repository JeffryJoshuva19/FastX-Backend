using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using FastXBusBooking.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;

namespace FastXBusBooking.Tests.Services
{
    [TestFixture]
    public class ScheduleServiceTests
    {
        private FastXDbContext _context;
        private Mock<IRepository<int, Schedule>> _repoMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private ScheduleService _service;

        [SetUp]
        public void Setup()
        {
            // In-memory DB
            var options = new DbContextOptionsBuilder<FastXDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            _context = new FastXDbContext(options);

            // Seed related entities to satisfy foreign keys
            var cityA = new LocationMaster { LocationId = 1, CityName = "CityA", State = "S1", Pincode = "P1" };
            var cityB = new LocationMaster { LocationId = 2, CityName = "CityB", State = "S2", Pincode = "P2" };
            var busType = new BusTypeMaster { BusTypeId = 1, TypeName = "Luxury" };
            var op = new BusOperator { OperatorId = 1, UserId = 10, OperatorName = "Op", ContactNumber = "123", Address = "123 Main Street", Email = "a@b.com", PasswordHash = "hashedpassword", Status = "Active" };
            var bus = new Bus { BusId = 100, OperatorId = 1, BusTypeId = 1, BusName = "Bus1", BusNumber = "BN1", TotalSeats = 40, IsActive = true, BusType = busType, Operator = op };
            var route = new BusRoute { RouteId = 200, OriginId = 1, Origin = cityA, DestinationId = 2, Destination = cityB, DistanceKm = 500, EstimatedTime = "5h" };

            _context.LocationMasters.AddRange(cityA, cityB);
            _context.BusTypeMasters.Add(busType);
            _context.BusOperators.Add(op);
            _context.Buses.Add(bus);
            _context.BusRoutes.Add(route);
            _context.SaveChanges();

            // Repository & HttpContext mocks
            _repoMock = new Mock<IRepository<int, Schedule>>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "10"),
                new Claim(ClaimTypes.Role, "2") // BusOperator
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
            _httpContextAccessorMock.Setup(a => a.HttpContext.User).Returns(principal);

            _service = new ScheduleService(_repoMock.Object, _context, _httpContextAccessorMock.Object);
        }

        [Test]
        public async Task AddAsync_Success()
        {
            var dto = new ScheduleRequestDto
            {
                BusId = 100,
                RouteId = 200,
                DepartureDateTime = DateTime.Now.AddHours(1),
                ArrivalDateTime = DateTime.Now.AddHours(2),
                Fare = 150,
                AvailableSeats = 30
            };
            var added = new Schedule { ScheduleId = 1, BusId = dto.BusId, RouteId = dto.RouteId, DepartureDateTime = dto.DepartureDateTime, ArrivalDateTime = dto.ArrivalDateTime, Fare = dto.Fare, AvailableSeats = dto.AvailableSeats };
            _repoMock.Setup(r => r.Add(It.IsAny<Schedule>())).ReturnsAsync(added);

            var res = await _service.AddAsync(dto);
            Assert.NotNull(res);
            Assert.AreEqual(1, res.ScheduleId);
            _repoMock.Verify(r => r.Add(It.IsAny<Schedule>()), Times.Once);
        }
        [Test]
        public void AddAsync_Fails_InvalidRole()
        {
            // Arrange
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, "1"),
        new Claim(ClaimTypes.Role, "1") // RoleId = 1 (not allowed)
    };
            var identity = new ClaimsIdentity(claims, "mock");
            var user = new ClaimsPrincipal(identity);

            var httpContext = new DefaultHttpContext
            {
                User = user
            };

            _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(httpContext);

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.AddAsync(new ScheduleRequestDto()));
        }


        [Test]
        public async Task UpdateAsync_Success()
        {
            var dto = new ScheduleRequestDto
            {
                BusId = 100,
                RouteId = 200,
                DepartureDateTime = DateTime.Now.AddHours(3),
                ArrivalDateTime = DateTime.Now.AddHours(4),
                Fare = 160,
                AvailableSeats = 35
            };
            var updated = new Schedule { ScheduleId = 5, BusId = 100, RouteId = 200, DepartureDateTime = dto.DepartureDateTime, ArrivalDateTime = dto.ArrivalDateTime, Fare = dto.Fare, AvailableSeats = dto.AvailableSeats };
            _repoMock.Setup(r => r.Update(5, It.IsAny<Schedule>())).ReturnsAsync(updated);

            var res = await _service.UpdateAsync(5, dto);
            Assert.NotNull(res);
            Assert.AreEqual(5, res.ScheduleId);
        }

        [Test]
        public async Task DeleteAsync_Success()
        {
            var schedule = new Schedule { ScheduleId = 10, BusId = 100, RouteId = 200, DepartureDateTime = DateTime.Now, ArrivalDateTime = DateTime.Now.AddHours(1), Fare = 100, AvailableSeats = 20 };
            _context.Schedules.Add(schedule);
            _context.SaveChanges();
            _repoMock.Setup(r => r.Delete(10)).ReturnsAsync(schedule);

            var res = await _service.DeleteAsync(10);
            Assert.IsTrue(res);
        }

        [Test]
        public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
        {
            var res = await _service.DeleteAsync(999);
            Assert.IsFalse(res);
        }

        [Test]
        public async Task GetByIdAsync_Success()
        {
            var schedule = new Schedule { ScheduleId = 15, BusId = 100, RouteId = 200, DepartureDateTime = DateTime.Now, ArrivalDateTime = DateTime.Now.AddHours(1), Fare = 110, AvailableSeats = 25, Bus = _context.Buses.First() };
            _context.Schedules.Add(schedule);
            _context.SaveChanges();

            var res = await _service.GetByIdAsync(15);
            Assert.NotNull(res);
            Assert.AreEqual(15, res.ScheduleId);
        }

        [Test]
        public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
        {
            var res = await _service.GetByIdAsync(999);
            Assert.IsNull(res);
        }

        [Test]
        public async Task GetAllAsync_ReturnsOwnedSchedules()
        {
            var schedule1 = new Schedule { ScheduleId = 20, BusId = 100, RouteId = 200, DepartureDateTime = DateTime.Now, ArrivalDateTime = DateTime.Now.AddHours(1), Fare = 120, AvailableSeats = 32, Bus = _context.Buses.First() };
            var schedule2 = new Schedule { ScheduleId = 21, BusId = 100, RouteId = 200, DepartureDateTime = DateTime.Now, ArrivalDateTime = DateTime.Now.AddHours(2), Fare = 130, AvailableSeats = 33, Bus = _context.Buses.First() };
            _context.Schedules.AddRange(schedule1, schedule2);
            _context.SaveChanges();

            var list = await _service.GetAllAsync();
            Assert.AreEqual(2, list.Count());
        }

        [Test]
        public async Task SearchSchedulesAsync_Found()
        {
            var schedule = new Schedule { ScheduleId = 30, BusId = 100, RouteId = 200, DepartureDateTime = DateTime.Today, ArrivalDateTime = DateTime.Today.AddHours(2), Fare = 140, AvailableSeats = 31, Bus = _context.Buses.First(), Route = _context.BusRoutes.First() };
            _context.Schedules.Add(schedule);
            _context.SaveChanges();

            var req = new SearchRequestDto { origin = "CityA", Destination = "CityB", TravelDate = DateTime.Today };
            var results = await _service.SearchSchedulesAsync(req);
            Assert.AreEqual(1, results.Count);
            Assert.AreEqual(schedule.ScheduleId, results.First().ScheduleId);
        }

        [Test]
        public async Task SearchSchedulesAsync_NoneFound()
        {
            var req = new SearchRequestDto { origin = "X", Destination = "Y", TravelDate = DateTime.Today };
            var results = await _service.SearchSchedulesAsync(req);
            Assert.IsEmpty(results);
        }
        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }
    }
}
