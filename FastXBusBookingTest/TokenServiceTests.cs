using FastXBusBooking.Models.DTOs;
using FastXBusBooking.Services;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace FastXBusBookingTests
{
    public class TokenServiceTests
    {
        private TokenService _tokenService;

        [SetUp]
        public void Setup()
        {
            var configValues = new Dictionary<string, string>
            {
                {"Jwt:Key", "ThisIsYourUltraSecureSuperJWTKey_WithEnoughLength_123456789!"},
                {"Jwt:Issuer", "FastX"},
                {"Jwt:Audience", "FastXUsers"},
                {"Jwt:ExpiresInMinutes", "60"}
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(configValues)
                .Build();

            _tokenService = new TokenService(configuration);
        }

        [Test]
        public void GenerateToken_ShouldReturnValidJwt()
        {
            // Arrange
            var user = new TokenUser
            {
                Username = "testuser",
                Role = "Admin"
            };

            // Act
            var token = _tokenService.GenerateToken(user);

            // Assert
            Assert.IsNotNull(token);
            Assert.That(token, Does.Contain("."));
            Console.WriteLine("Generated Token:");
            Console.WriteLine(token);
        }
    }
}
