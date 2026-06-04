using Microsoft.AspNetCore.Mvc;

namespace backend.Auth;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Username and password are required" });
        }

        var response = _authService.Login(request);
        
        if (!response.Success)
        {
            return Unauthorized(response);
        }

        return Ok(response);
    }

    [HttpGet("demo-users")]
    public IActionResult GetDemoUsers()
    {
        return Ok(new 
        { 
            demo_users = new[] 
            {
                new { username = "manager", password = "password123", role = "manager", fullName = "John Manager" },
                new { username = "employee", password = "password123", role = "employee", fullName = "Jane Employee" },
                new { username = "alice", password = "password123", role = "manager", fullName = "Alice Admin" }
            }
        });
    }
}
