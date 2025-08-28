using FastXBusBooking.Contexts;
using FastXBusBooking.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FastXBusBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RouteController : ControllerBase
    {
        private readonly FastXDbContext _context;

        public RouteController(FastXDbContext context)
        {
            _context = context;
        }

        // GET: api/Route
        [HttpGet("routes")]
        public async Task<ActionResult<IEnumerable<BusRoute>>> GetRoutes()
        {
            return await _context.BusRoutes
                .Include(r => r.Origin)
                .Include(r => r.Destination)
                .ToListAsync();
        }

        // (you probably already have POST/PUT/DELETE here)
    }

}
