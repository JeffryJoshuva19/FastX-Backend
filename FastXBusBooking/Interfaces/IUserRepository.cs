using FastXBusBooking.Models;

namespace FastXBusBooking.Interfaces
{
    public interface IUserRepository : IRepository<int, User>
    {
        Task<User> GetByEmailAsync(string email);
        //Task AddAsync(User user);

    }
}
