using FastXBusBooking.Contexts;
using FastXBusBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastXBusBooking.Repositories
{
    public class ScheduleRepository : RepositoryDB<int, Schedule>
    {
        public ScheduleRepository(FastXDbContext context) : base(context) { }

        public override async Task<IEnumerable<Schedule>> GetAll()
        {
            return await _context.Schedules.ToListAsync();
        }

        public override async Task<Schedule> GetById(int key)
        {
            return await _context.Schedules.FirstOrDefaultAsync(s => s.ScheduleId == key);
        }
    }

}
