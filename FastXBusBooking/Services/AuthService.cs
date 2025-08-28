using BCrypt.Net;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using FastXBusBooking.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FastXBusBooking.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;
        //private readonly UserRepository _userRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRepository<int, BusOperator> _busOperatorRepository;

        public AuthService(
            IUserRepository userRepository,
            IRepository<int, BusOperator> busOperatorRepository,
            IConfiguration config)
        {
            _userRepository = userRepository;
            _busOperatorRepository = busOperatorRepository;
            _config = config;
        }

        public async Task<string> RegisterAsync(RegisterUserDto dto)
        {
            if (await _userRepository.GetByEmailAsync(dto.Email) != null)
                return "Email already registered.";

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                PhoneNumber = dto.PhoneNumber,
                Gender = dto.Gender,
                Address = dto.Address,
                RoleId = dto.RoleId
            };

            //await _userRepository.Add(user);
            var addedUser = await _userRepository.Add(user);

            //return "Registered successfully";
            if (dto.RoleId == 2) 
            {
                var operatorEntity = new BusOperator
                {
                    OperatorName = dto.Name,
                    Email = dto.Email,
                    ContactNumber = dto.PhoneNumber,
                    PasswordHash = hashedPassword,
                    Address = dto.Address,
                    Status = "Pending",
                    UserId = addedUser.UserId,
                    //CreatedAt = DateTime.UtcNow
                };
                await _busOperatorRepository.Add(operatorEntity);
            }

            return "Registered successfully";
        }
        

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
        {
            Console.WriteLine("🔐 Login Attempt");
            Console.WriteLine($"📨 Input Email: {dto.Email}");

            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid credentials");

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.RoleId.ToString()),
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"]
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return new LoginResponseDto
            {
                Email = user.Email,
                Token = tokenHandler.WriteToken(token)
            };
        }
    }
}
