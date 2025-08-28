using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using FastXBusBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastXBusBooking.Repositories
{
    public class UserRepository : RepositoryDB<int, User>, IUserRepository
    {
        public UserRepository(FastXDbContext context) : base(context) { }

        public override async Task<IEnumerable<User>> GetAll()
        {
            return await _context.Users.ToListAsync();
        }

        public override async Task<User> GetById(int key)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == key);
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
