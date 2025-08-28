using FastXBusBooking.Contexts;
using FastXBusBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastXBusBooking.Repositories
{
    public class SeatRepository : RepositoryDB<int, Seat>
    {
        public SeatRepository(FastXDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Seat>> GetAll()
        {
            return await _context.Seats.ToListAsync();
        }

        public override async Task<Seat> GetById(int key)
        {
            return await _context.Seats.FirstOrDefaultAsync(s => s.SeatId == key);
        }
    }
}
