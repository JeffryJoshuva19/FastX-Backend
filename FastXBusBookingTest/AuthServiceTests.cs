using System;
using System.Threading.Tasks;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using FastXBusBooking.Services;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace FastXBusBooking.Tests.Services
{
    [TestFixture]
    public class AuthServiceTests
    {
        private Mock<IUserRepository> _userRepoMock;
        private Mock<IRepository<int, BusOperator>> _busOperatorRepoMock;
        private IConfiguration _config;
        private AuthService _service;

        [SetUp]
        public void Setup()
        {
            _userRepoMock = new Mock<IUserRepository>();
            _busOperatorRepoMock = new Mock<IRepository<int, BusOperator>>();

            var inMemorySettings = new Dictionary<string, string>
            {
                { "Jwt:Key", "ThisIsYourUltraSecureSuperJWTKey_WithEnoughLength_123456789!" },
                { "Jwt:Issuer", "TestIssuer" },
                { "Jwt:Audience", "TestAudience" }
            };

            _config = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _service = new AuthService(
                _userRepoMock.Object,
                _busOperatorRepoMock.Object,
                _config
            );
        }

        [Test]
        public async Task RegisterAsync_ShouldRegisterUser_WhenEmailNotExists()
        {
            // Arrange
            var dto = new RegisterUserDto
            {
                Name = "John Doe",
                Email = "john@example.com",
                Password = "Password123",
                PhoneNumber = "1234567890",
                Gender = "Male",
                Address = "Some Address",
                RoleId = 1
            };

            _userRepoMock.Setup(r => r.GetByEmailAsync(dto.Email)).ReturnsAsync((User)null);
            _userRepoMock.Setup(r => r.Add(It.IsAny<User>())).ReturnsAsync((User u) =>
            {
                u.UserId = 10;
                return u;
            });

            // Act
            var result = await _service.RegisterAsync(dto);

            // Assert
            Assert.AreEqual("Registered successfully", result);
            _busOperatorRepoMock.Verify(r => r.Add(It.IsAny<BusOperator>()), Times.Never);
        }

        [Test]
        public async Task RegisterAsync_ShouldRegisterBusOperator_WhenRoleIdIs2()
        {
            // Arrange
            var dto = new RegisterUserDto
            {
                Name = "Operator",
                Email = "op@example.com",
                Password = "Password123",
                PhoneNumber = "1234567890",
                Gender = "Male",
                Address = "Some Address",
                RoleId = 2
            };

            _userRepoMock.Setup(r => r.GetByEmailAsync(dto.Email)).ReturnsAsync((User)null);
            _userRepoMock.Setup(r => r.Add(It.IsAny<User>())).ReturnsAsync((User u) =>
            {
                u.UserId = 20;
                return u;
            });

            // Act
            var result = await _service.RegisterAsync(dto);

            // Assert
            Assert.AreEqual("Registered successfully", result);
            _busOperatorRepoMock.Verify(r => r.Add(It.IsAny<BusOperator>()), Times.Once);
        }

        [Test]
        public async Task RegisterAsync_ShouldFail_WhenEmailAlreadyExists()
        {
            // Arrange
            var dto = new RegisterUserDto
            {
                Email = "existing@example.com"
            };

            _userRepoMock.Setup(r => r.GetByEmailAsync(dto.Email)).ReturnsAsync(new User());

            // Act
            var result = await _service.RegisterAsync(dto);

            // Assert
            Assert.AreEqual("Email already registered.", result);
        }

        [Test]
        public async Task LoginAsync_ShouldReturnToken_WhenCredentialsAreValid()
        {
            // Arrange
            var password = "Password123";
            var hashed = BCrypt.Net.BCrypt.HashPassword(password);

            var dto = new LoginRequestDto
            {
                Email = "user@example.com",
                Password = password
            };

            var user = new User
            {
                UserId = 1,
                Email = dto.Email,
                PasswordHash = hashed,
                RoleId = 1
            };

            _userRepoMock.Setup(r => r.GetByEmailAsync(dto.Email)).ReturnsAsync(user);

            // Act
            var result = await _service.LoginAsync(dto);

            // Assert
            Assert.AreEqual(user.Email, result.Email);
            Assert.IsNotNull(result.Token);
        }

        [Test]
        public void LoginAsync_ShouldThrow_WhenInvalidCredentials()
        {
            // Arrange
            var dto = new LoginRequestDto
            {
                Email = "user@example.com",
                Password = "wrongpass"
            };

            _userRepoMock.Setup(r => r.GetByEmailAsync(dto.Email)).ReturnsAsync((User)null);

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.LoginAsync(dto));
        }
    }
}
