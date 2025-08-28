using FastXBusBooking.Models.DTOs;

namespace FastXBusBooking.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(TokenUser user);
    }
}
