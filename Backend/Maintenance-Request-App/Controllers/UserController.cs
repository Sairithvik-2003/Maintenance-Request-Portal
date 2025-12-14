using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maintenance_Request_App.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "admin")] //  Admin-Only Access
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllUsers();

                if (users.Count == 0)
                    return NotFound("No users found.");

                return Ok(users);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in /api/users: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "admin")] //  Admin-Only Access
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                var user = await _userService.GetUserById(id);

                if (user == null)
                    return NotFound($"User with ID {id} not found.");

                return Ok(user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in /api/users/{id}: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }
        
        [HttpPost]
        [Authorize(Roles = "admin")] //  Admin-Only Access
        public async Task<IActionResult> CreateUser([FromBody] UserCreationRequestDto request)
        {
            try
            {
                var user = await _userService.CreateUser(request);

                if (user == null)
                    return BadRequest("Failed to create user.");

                return CreatedAtAction(nameof(CreateUser), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in /api/users (CreateUser): {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin")] //  Admin-Only Access
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateRequestDto request)
        {
            try
            {
                var user = await _userService.UpdateUser(id, request);

                if (user == null)
                    return NotFound($"User with ID {id} not found or update failed.");

                return Ok(user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in /api/users/{id} (UpdateUser): {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")] //  Admin-Only Access
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var success = await _userService.DeleteUser(id);

                if (!success)
                    return NotFound($"User with ID {id} not found or could not be deleted.");

                return NoContent(); //  204 No Content on successful deletion
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in /api/users/{id} (DeleteUser): {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet("pending-staff")]
        [Authorize(Roles = "admin")] //  Admin-Only Access
        public async Task<IActionResult> GetPendingStaff()
        {
            try
            {
                var pendingStaff = await _userService.GetPendingStaff();

                if (pendingStaff.Count == 0)
                    return NotFound("No pending staff accounts found.");

                return Ok(pendingStaff);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in /api/users/pending-staff: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "admin")] //  Admin-Only Access
        public async Task<IActionResult> ApproveStaff(int id)
        {
            try
            {
                var success = await _userService.ApproveStaff(id);

                if (!success)
                    return BadRequest("Failed to approve staff or invalid request.");

                return Ok($"Staff with ID {id} has been approved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in /api/users/{id}/approve: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpPut("{id}/reject")]
        [Authorize(Roles = "admin")] //  Admin-Only Access
        public async Task<IActionResult> RejectStaff(int id)
        {
            try
            {
                var success = await _userService.RejectStaff(id);

                if (!success)
                    return BadRequest("Failed to reject staff or invalid request.");

                return Ok($"Staff with ID {id} has been rejected.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in /api/users/{id}/reject: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        //[HttpPut("{id}/status/{newStatus}")]
        //[Authorize(Roles = "admin")] //  Admin-only access
        //public async Task<IActionResult> UpdateUserStatus(int id, string newStatus)
        //{
        //    try
        //    {
        //        var success = await _userService.UpdateUserStatus(id, newStatus);
        //        if (!success)
        //        {
        //            return BadRequest("Failed to update user status. Allowed values: 'Activate', 'Deactivate'.");
        //        }
        //        return Ok($"User status updated to '{newStatus}'.");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error updating user status: {ex.Message}");
        //        return BadRequest(ex.Message); //  Return validation message correctly
        //    }
        //}
        [HttpPut("{id}/status/{newStatus}")]
        [Authorize(Roles = "admin")] //  Admin-only access
        public async Task<IActionResult> UpdateUserStatus(int id, string newStatus)
        {
            try
            {
                var success = await _userService.UpdateUserStatus(id, newStatus);
                if (!success)
                {
                    return BadRequest("Failed to update user status. Allowed values: 'Activate', 'Deactivate'.");
                }
                return Ok($"User status updated to '{newStatus}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating user status: {ex.Message}");
                return BadRequest(ex.Message); //  Return meaningful error message
            }
        }

    }
}
