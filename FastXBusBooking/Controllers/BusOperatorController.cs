using FastXBusBooking.Contexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System;
using System.Security.Claims;

namespace FastXBusBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "2")]
    public class BusOperatorController : ControllerBase
    {
        private readonly FastXDbContext _context;

        public BusOperatorController(FastXDbContext context)
        {
            _context = context;
        }

        // ✅ Get passenger bookings for current operator
        [HttpGet("my-passenger-bookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            try
            {
                // ✅ Extract the logged-in user's ID from JWT token
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                // ✅ Find the operatorId linked to this user
                var operatorId = await _context.BusOperators
                    .Where(o => o.UserId == userId)
                    .Select(o => o.OperatorId)
                    .FirstOrDefaultAsync();

                if (operatorId == 0)
                {
                    return Unauthorized("Operator not found.");
                }

                // ✅ Get all bookings where the bus belongs to this operator
                var bookings = await _context.Bookings
                    .Include(b => b.User)              // who booked
                    .Include(b => b.Schedule)          // schedule info
                        .ThenInclude(s => s.Bus)
                    .Where(b => b.Schedule.Bus.OperatorId == operatorId)
                    .Select(b => new
                    {
                        BookingId = b.BookingId,
                        PassengerName = b.User.Name,
                        BusName = b.Schedule.Bus.BusName,
                        BusNumber = b.Schedule.Bus.BusNumber,
                        Route = b.Schedule.Route.Origin.CityName + " → " + b.Schedule.Route.Destination.CityName,
                        Departure = b.Schedule.DepartureDateTime,
                        Arrival = b.Schedule.ArrivalDateTime,
                        SeatsBooked = b.BookingDetails.Count(),
                        Amount = b.TotalAmount,
                        Status = b.BookingStatus
                    })
                    .ToListAsync();

                return Ok(bookings);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // ✅ Get Dashboard Summary for Operator
        [HttpGet("dashboard-summary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var operatorId = await _context.BusOperators
                    .Where(o => o.UserId == userId)
                    .Select(o => o.OperatorId)
                    .FirstOrDefaultAsync();

                if (operatorId == 0)
                {
                    return Unauthorized("Operator not found.");
                }

                // ✅ Get operator-specific bookings
                var bookings = _context.Bookings
                    .Include(b => b.Schedule)
                        .ThenInclude(s => s.Bus)
                    .Where(b => b.Schedule.Bus.OperatorId == operatorId);

                var totalBookings = await bookings.CountAsync();
                var totalRevenue = await bookings
                    .Where(b => b.BookingStatus.StatusName == "Booked") // only confirmed
                    .SumAsync(b => (decimal?)b.TotalAmount) ?? 0;

                var totalBuses = await _context.Buses.CountAsync(b => b.OperatorId == operatorId);

                var totalPassengers = await bookings
                    .Select(b => b.UserId)
                    .Distinct()
                    .CountAsync();

                var upcomingSchedules = await _context.Schedules
                    .Include(s => s.Bus)
                    .Include(s => s.Route)
                        .ThenInclude(r => r.Origin)
                    .Include(s => s.Route)
                        .ThenInclude(r => r.Destination)
                    .Where(s => s.Bus.OperatorId == operatorId && s.DepartureDateTime > DateTime.Now)
                    .OrderBy(s => s.DepartureDateTime)
                    .Take(5)
                    .Select(s => new
                    {
                        s.ScheduleId,
                        s.Bus.BusNumber,
                        Route = s.Route.Origin.CityName + " → " + s.Route.Destination.CityName,
                        s.DepartureDateTime,
                        s.ArrivalDateTime,
                        s.Fare
                    })
                    .ToListAsync();

                return Ok(new
                {
                    TotalBookings = totalBookings,
                    TotalRevenue = totalRevenue,
                    TotalBuses = totalBuses,
                    TotalPassengers = totalPassengers,
                    UpcomingSchedules = upcomingSchedules
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("dashboard-graphs")]
        public async Task<IActionResult> GetDashboardGraphs()
        {
            try
            {
                // 🔹 Get logged-in user ID
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                // 🔹 Get operatorId for this user
                var operatorId = await _context.BusOperators
                    .Where(o => o.UserId == userId)
                    .Select(o => o.OperatorId)
                    .FirstOrDefaultAsync();

                if (operatorId == 0)
                {
                    return Unauthorized("Operator not found.");
                }

                // 🔹 1. Monthly Revenue Trend
                var monthlyRevenue = await _context.Bookings
                    .Where(b => b.Schedule.Bus.OperatorId == operatorId && b.BookingStatus.StatusName == "Booked")
                    .GroupBy(b => new { b.BookingDate.Year, b.BookingDate.Month })
                    .Select(g => new
                    {
                        Month = g.Key.Month,
                        Year = g.Key.Year,
                        Revenue = g.Sum(b => b.TotalAmount)
                    })
                    .OrderBy(g => g.Year).ThenBy(g => g.Month)
                    .ToListAsync();

                // 🔹 2. Monthly Bookings Trend
                var monthlyBookings = await _context.Bookings
                    .Where(b => b.Schedule.Bus.OperatorId == operatorId)
                    .GroupBy(b => new { b.BookingDate.Year, b.BookingDate.Month })
                    .Select(g => new
                    {
                        Month = g.Key.Month,
                        Year = g.Key.Year,
                        Count = g.Count()
                    })
                    .OrderBy(g => g.Year).ThenBy(g => g.Month)
                    .ToListAsync();

                // 🔹 3. Bus Utilization (average seat fill rate per bus)
                // 3. Bus Utilization (avg seat fill rate per bus)
                var busUtilization = await _context.Buses
                    .Where(b => b.OperatorId == operatorId)
                    .Select(b => new
                    {
                        Bus = b.BusName + " (" + b.BusNumber + ")",
                        Capacity = b.TotalSeats,
                        TotalSchedules = _context.Schedules.Count(s => s.BusId == b.BusId),
                        SeatsBooked = _context.Bookings
                            .Where(bo => bo.Schedule.BusId == b.BusId)
                            .SelectMany(bo => bo.BookingDetails)
                            .Count()
                    })
                    .Select(x => new
                    {
                        x.Bus,
                        Utilization = x.TotalSchedules == 0
                            ? 0
                            : Math.Round((double)x.SeatsBooked / (x.Capacity * x.TotalSchedules) * 100, 2)
                    })
                    .ToListAsync();

                // 🔹 4. Route Popularity (bookings per route)
                var routePopularity = await _context.Bookings
                    .Where(b => b.Schedule.Bus.OperatorId == operatorId)
                    .GroupBy(b => new
                    {
                        Origin = b.Schedule.Route.Origin.CityName,
                        Destination = b.Schedule.Route.Destination.CityName
                    })
                    .Select(g => new
                    {
                        Route = g.Key.Origin + " → " + g.Key.Destination,
                        Count = g.Count()
                    })
                    .OrderByDescending(g => g.Count)
                    .ToListAsync();

                return Ok(new
                {
                    MonthlyRevenue = monthlyRevenue,
                    MonthlyBookings = monthlyBookings,
                    BusUtilization = busUtilization,
                    RoutePopularity = routePopularity
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }

}
