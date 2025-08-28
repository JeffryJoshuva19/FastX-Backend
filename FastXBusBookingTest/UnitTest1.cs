//using FastXBusBooking.Interfaces;
//using FastXBusBooking.Models;
//using FastXBusBooking.Models.DTOs;
//using FastXBusBooking.Services;
//using Moq;
//using NUnit.Framework;
//using System.Threading.Tasks;

//namespace FastXBusBooking.Tests
//{
//    [TestFixture]
//    public class BusServiceTests
//    {
//        private Mock<IRepository<int, Bus>> _busRepoMock;
//        private IBusService _busService;

//        [SetUp]
//        public void Setup()
//        {
//            _busRepoMock = new Mock<IRepository<int, Bus>>();
//            _busService = new BusService(_busRepoMock.Object);
//        }

//        [Test]
//        public async Task AddAsync_ShouldReturnBusResponseDto_WhenValidInput()
//        {
//            // Arrange
//            var busRequest = new BusRequestDto
//            {
//                BusNumber = "TN12AB1234",
//                BusName = "BlueStar Express",
//                BusTypeId = 1,
//                OperatorId = 2,
//                TotalSeats = 40,
//                IsActive = true
//            };

//            var createdBus = new Bus
//            {
//                BusId = 101,
//                BusNumber = busRequest.BusNumber,
//                BusName = busRequest.BusName,
//                BusTypeId = busRequest.BusTypeId,
//                OperatorId = busRequest.OperatorId,
//                TotalSeats = busRequest.TotalSeats,
//                IsActive = busRequest.IsActive
//            };

//            _busRepoMock.Setup(r => r.Add(It.IsAny<Bus>())).ReturnsAsync(createdBus);

//            // Act
//            var result = await _busService.AddAsync(busRequest);

//            // Assert
//            Assert.NotNull(result);
//            Assert.That(result.BusId, Is.EqualTo(101));
//            Assert.That(result.BusNumber, Is.EqualTo(busRequest.BusNumber));
//        }
//    }
//}
