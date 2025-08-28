using FastXBusBooking.Models.DTOs;
namespace FastXBusBooking.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterUserDto dto);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    }

}
