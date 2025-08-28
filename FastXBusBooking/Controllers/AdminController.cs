using FastXBusBooking.Contexts;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;


namespace FastXBusBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "1")]
    [EnableCors("DefaultCORS")]

    public class AdminController : ControllerBase
    {
        private readonly FastXDbContext _context;

        public AdminController(FastXDbContext context)
        {
            _context = context;
        }

        [HttpGet("all-users")]
        public IActionResult GetAllUsers()
        {
            var users = _context.Users
                .Include(u => u.Role) // Optional: if you want to show Role info
                .Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Email,
                    u.PhoneNumber,
                    u.Address,
                    u.RoleId,
                    Role = u.Role != null ? u.Role.RoleName : null
                })
                .ToList();

            return Ok(users);
        }

        [HttpGet("all-bus-operators")]
        public IActionResult GetAllBusOperators()
        {
            var operators = _context.BusOperators
                .Select(o => new
                {
                    o.OperatorId,
                    o.OperatorName, 
                    o.Email,
                    o.Address,
                    o.Status
                })
                .ToList();

            return Ok(operators);
        }

        [HttpPut("update-operator-status/{busOperatorId}")]
        public IActionResult UpdateBusOperatorStatus(int busOperatorId, [FromBody] string newStatus)
        {
            var operatorEntity = _context.BusOperators
        .FirstOrDefault(o => o.OperatorId == busOperatorId); // 👈 Correct field name

            if (operatorEntity == null)
                return NotFound("Bus Operator not found");

            operatorEntity.Status = newStatus;
            _context.SaveChanges();

            return Ok($"Bus Operator status updated to {newStatus}");
        }

        [HttpGet("locations")]
        public async Task<ActionResult<IEnumerable<LocationMaster>>> GetLocations()
        {
            return await _context.LocationMasters.ToListAsync();
        }

        [HttpPost("locations")]
        public async Task<ActionResult<LocationMaster>> AddLocation(LocationMaster location)
        {
            _context.LocationMasters.Add(location);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLocationById), new { id = location.LocationId }, location);
        }

        [HttpGet("locations/{id}")]
        public async Task<ActionResult<LocationMaster>> GetLocationById(int id)
        {
            var location = await _context.LocationMasters.FindAsync(id);
            if (location == null) return NotFound();
            return location;
        }

        [HttpPut("locations/{id}")]
        public async Task<IActionResult> UpdateLocation(int id, LocationMaster updatedLocation)
        {
            if (id != updatedLocation.LocationId) return BadRequest();

            _context.Entry(updatedLocation).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("locations/{id}")]
        public async Task<IActionResult> DeleteLocation(int id)
        {
            var location = await _context.LocationMasters.FindAsync(id);
            if (location == null) return NotFound();

            _context.LocationMasters.Remove(location);
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpGet("routes")]
        public async Task<ActionResult<IEnumerable<BusRoute>>> GetRoutes()
        {
            return await _context.BusRoutes
                .Include(r => r.Origin)
                .Include(r => r.Destination)
                .ToListAsync();
        }

        [HttpPost("routes")]
        public async Task<ActionResult<BusRoute>> AddRoute(BusRouteRequestDto dto)
        {
            var route = new BusRoute
            {
                OriginId = dto.OriginId,
                DestinationId = dto.DestinationId,
                DistanceKm = dto.DistanceKm,
                EstimatedTime = dto.EstimatedTime
            };
            _context.BusRoutes.Add(route);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetRouteById), new { id = route.RouteId }, route);
        }


        [HttpGet("routes/{id}")]
        public async Task<ActionResult<BusRoute>> GetRouteById(int id)
        {
            var route = await _context.BusRoutes
                .Include(r => r.Origin)
                .Include(r => r.Destination)
                .FirstOrDefaultAsync(r => r.RouteId == id);

            if (route == null) return NotFound();
            return route;
        }

        [HttpPut("routes/{id}")]
        public async Task<ActionResult<BusRoute>> UpdateRoute(int id, BusRouteRequestDto dto)
        {
            var route = await _context.BusRoutes.FindAsync(id);

            if (route == null)
            {
                return NotFound($"Route with ID {id} not found.");
            }

            // Update the properties
            route.OriginId = dto.OriginId;
            route.DestinationId = dto.DestinationId;
            route.DistanceKm = dto.DistanceKm;
            route.EstimatedTime = dto.EstimatedTime;

            _context.BusRoutes.Update(route);
            await _context.SaveChangesAsync();

            return Ok(route); // Or NoContent() if you don't want to return the updated object
        }


        [HttpDelete("routes/{id}")]
        public async Task<IActionResult> DeleteRoute(int id)
        {
            var route = await _context.BusRoutes.FindAsync(id);
            if (route == null) return NotFound();

            _context.BusRoutes.Remove(route);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Admin/all-bookings
        [HttpGet("all-bookings")]
        public async Task<ActionResult<IEnumerable<object>>> GetAllBookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Schedule)
                    .ThenInclude(s => s.Bus)
                .Include(b => b.Schedule)
                    .ThenInclude(s => s.Route)
                .Select(b => new
                {
                    b.BookingId,
                    UserName = b.User.Name,
                    UserEmail = b.User.Email,
                    BusName = b.Schedule.Bus.BusName,
                    Route = $"{b.Schedule.Route.Origin.CityName} → {b.Schedule.Route.Destination.CityName}",
                    b.Schedule.DepartureDateTime,
                    b.Schedule.ArrivalDateTime,
                    b.TotalAmount,
                    //b.Status,
                    b.PaymentStatus
                })
                .ToListAsync();

            return Ok(bookings);
        }
        [HttpGet("dashboard-stats")]
        public IActionResult GetDashboardStats()
        {
            var stats = new
            {
                totalUsers = _context.Users.Count(),
                totalOperators = _context.BusOperators.Count(),
                totalBuses = _context.Buses.Count(),
                totalBookings = _context.Bookings.Count(),

            };
            return Ok(stats);
        }

        // 1️⃣ Booking Trend (already exists in your code)
        [HttpGet("booking-trend")]
        public IActionResult GetBookingTrend()
        {
            var data = _context.Bookings
                .GroupBy(b => b.BookingDate.Month)
                .Select(g => new
                {
                    MonthNumber = g.Key,
                    Bookings = g.Count()
                })
                .OrderBy(x => x.MonthNumber)
                .AsEnumerable() // switch to client-side
                .Select(x => new
                {
                    Month = new DateTime(2025, x.MonthNumber, 1).ToString("MMM"),
                    x.Bookings
                })
                .ToList();

            return Ok(data);
        }


        // 2️⃣ Bookings by Bus Operator (Bar Chart)
        [HttpGet("bookings-by-operator")]
        public IActionResult GetBookingsByOperator()
        {
            var data = _context.Bookings
                .GroupBy(b => b.UserId)
                .Select(g => new
                {
                    OperatorName = _context.BusOperators
                        .Where(o => o.UserId == g.Key)
                        .Select(o => o.OperatorName)
                        .FirstOrDefault(),
                    Bookings = g.Count()
                })
                .OrderByDescending(x => x.Bookings)
                .ToList();

            return Ok(data);
        }

        // 3️⃣ Bookings by Payment Method (Pie Chart)
        [HttpGet("bookings-by-payment")]
        public IActionResult GetBookingsByPayment()
        {
            var data = _context.Payments
                .GroupBy(p => p.PaymentMethod)
                .Select(g => new
                {
                    PaymentMethod = g.Key,
                    Count = g.Count()
                })
                .ToList();

            return Ok(data);
        }

        // 4️⃣ Revenue by Month (Bar/Donut Chart)
        [HttpGet("monthly-revenue")]
        public IActionResult GetMonthlyRevenue()
        {
            var data = _context.Payments
                .Where(p => p.PaymentStatusId != null &&
                            _context.PaymentStatusMasters
                                .Any(s => s.PaymentStatusId == p.PaymentStatusId && s.StatusName == "Paid"))
                .GroupBy(p => p.PaymentDate.Month)
                .Select(g => new
                {
                    MonthNumber = g.Key,
                    Revenue = g.Sum(x => x.Amount)
                })
                .OrderBy(x => x.MonthNumber)
                .AsEnumerable() // switch to client side for formatting
                .Select(x => new
                {
                    Month = new DateTime(2025, x.MonthNumber, 1).ToString("MMM"),
                    x.Revenue
                })
                .ToList();

            return Ok(data);
        }

        [HttpGet("top-routes")]
        public IActionResult GetTopRoutes()
        {
            var data = _context.Bookings
                .Join(_context.Schedules,
                    booking => booking.ScheduleId,
                    schedule => schedule.ScheduleId,
                    (booking, schedule) => new { booking, schedule })
                .Join(_context.BusRoutes,
                    bs => bs.schedule.RouteId,
                    route => route.RouteId,
                    (bs, route) => new
                    {
                        bs.booking,
                        route.OriginId,
                        route.DestinationId
                    })
                .Join(_context.LocationMasters,
                    br => br.OriginId,
                    loc => loc.LocationId,
                    (br, origin) => new
                    {
                        br.booking,
                        br.DestinationId,
                        OriginName = origin.CityName
                    })
                .Join(_context.LocationMasters,
                    br => br.DestinationId,
                    loc => loc.LocationId,
                    (br, destination) => new
                    {
                        br.booking,
                        OriginName = br.OriginName,
                        DestinationName = destination.CityName
                    })
                .AsEnumerable() // ✅ Switch to LINQ-to-Objects
                .GroupBy(x => new { x.OriginName, x.DestinationName })
                .Select(g => new
                {
                    Route = g.Key.OriginName + " - " + g.Key.DestinationName,
                    Bookings = g.Count()
                })
                .OrderByDescending(x => x.Bookings)
                .Take(5)
                .ToList();

            return Ok(data);
        }



    }

}
