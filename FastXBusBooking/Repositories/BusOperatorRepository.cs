using FastXBusBooking.Contexts;
using FastXBusBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastXBusBooking.Repositories
{
    public class BusOperatorRepository : RepositoryDB<int, BusOperator>
    {
        public BusOperatorRepository(FastXDbContext context) : base(context) { }

        public override async Task<IEnumerable<BusOperator>> GetAll()
        {
            return await _context.BusOperators.ToListAsync();
        }

        public override async Task<BusOperator> GetById(int key)
        {
            return await _context.BusOperators.FirstOrDefaultAsync(o => o.OperatorId == key);
        }
    }
}
