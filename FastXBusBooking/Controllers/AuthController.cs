using FastXBusBooking.Interfaces;
using FastXBusBooking.Models.DTOs;
using log4net;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
[EnableCors("DefaultCORS")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILog _auditLogger;

    public AuthController(IAuthService authService,ILog auditLogger)
    {
        _authService = authService;
        _auditLogger = auditLogger;

    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto dto)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        try
        {
            var result = await _authService.RegisterAsync(dto);
            if (result.Contains("success"))
                _auditLogger.Info($"User '{dto.Email}' registered successfully from IP {ip}");
            return Ok(new { message = result });
        }
        catch (Exception ex)
        {
            _auditLogger.Warn($"Failed registration attempt for '{dto.Email}' from IP {ip} - {ex.Message}");
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

        try
        {
            var result = await _authService.LoginAsync(dto);
            _auditLogger.Info($"User '{dto.Email}' logged in successfully from IP {ip}");

            return Ok(result);
        }
        catch (Exception ex)
        {
                        _auditLogger.Warn($"Failed login attempt for '{dto.Email}' from IP {ip} - {ex.Message}");

            Console.WriteLine($"❌ Login Error: {ex.Message}");
            return Unauthorized(new { error = "Invalid email or password" });
        }
    }
}
