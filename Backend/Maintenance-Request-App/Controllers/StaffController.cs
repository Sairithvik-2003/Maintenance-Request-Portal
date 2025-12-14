using Maintenance_Request_App.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maintenance_Request_App.Controllers
{
    [Route("api/staff")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IUserService _userService;

        public StaffController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("available")]
        [Authorize(Roles = "admin")] //  Admin-only access
        public async Task<IActionResult> GetAvailableStaff()
        {
            try
            {
                var staffMembers = await _userService.GetAvailableStaff();

                if (staffMembers == null || !staffMembers.Any())
                    return NotFound("No available staff members found.");

                return Ok(staffMembers);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching staff members: {ex.Message}");
                return StatusCode(500, "Internal server error. Please try again.");
            }
        }
    }
}
