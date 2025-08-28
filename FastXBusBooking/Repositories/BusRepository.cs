using FastXBusBooking.Contexts;
using FastXBusBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastXBusBooking.Repositories
{
    public class BusRepository : RepositoryDB<int, Bus>
    {
        public BusRepository(FastXDbContext context) : base(context) { }

        public override async Task<IEnumerable<Bus>> GetAll()
        {
            return await _context.Buses.ToListAsync();
        }

        public override async Task<Bus> GetById(int key)
        {
            return await _context.Buses.FirstOrDefaultAsync(b => b.BusId == key);
        }
    }
}
