using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Maintenance_Request_App.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            try
            {
                var user = await _userService.RegisterUser(request);

                if (user == null)
                    return BadRequest("Failed to register user.");

                return CreatedAtAction(nameof(Register), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in register API: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            try
            {
                var token = await _userService.LoginUser(request);

                if (token == null)
                    return Unauthorized("Invalid email or password, or your account is deactivated."); // ✅ NEW: Handles deactivated users

                return Ok(new { token });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in login API: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }


        [HttpGet("me")]
        [Authorize] // Ensures only authenticated users can access
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email); // Extract email from JWT
                if (email == null)
                    return Unauthorized("Invalid token.");

                var user = await _userService.GetCurrentUser(email);
                if (user == null)
                    return NotFound("User not found.");

                return Ok(new
                {
                    user.Id,
                    user.Name,
                    user.Email,
                    user.Role,
                    user.Status,
                    user.CreatedAt
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in /api/auth/me: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

    }
}
