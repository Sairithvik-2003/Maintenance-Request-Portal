using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Maintenance_Request_App.Controllers
{
    [Route("api/worknotes")]
    [ApiController]
    public class WorkNoteController : ControllerBase
    {
        private readonly IWorkNoteService _workNoteService;

        public WorkNoteController(IWorkNoteService workNoteService)
        {
            _workNoteService = workNoteService;
        }

        [HttpPost]
        [Authorize(Roles = "staff")] //  Only staff can add work notes
        public async Task<IActionResult> AddWorkNote([FromBody] WorkNoteDto workNoteDto)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token.");

                var success = await _workNoteService.AddWorkNote(workNoteDto.RequestId, workNoteDto.Note, email);

                if (!success)
                    return BadRequest("Failed to add work note.");

                return Ok(new { message = "Work note successfully added." });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Maintenance request not found." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding work note: {ex.Message}");
                return StatusCode(500, new { message = "Internal server error." });
            }
        }

        [HttpGet("request/{requestId}")]
        [Authorize(Roles = "staff")] //  Only staff can view work notes
        public async Task<IActionResult> GetWorkNotesByRequestId(int requestId)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token.");

                var workNotes = await _workNoteService.GetWorkNotesByRequestId(requestId, email);

                if (workNotes == null || workNotes.Count == 0)
                    return NotFound("No work notes found for this request.");

                return Ok(workNotes);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Request not found.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving work notes: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet("staff/{staffId}")]
        [Authorize(Roles = "admin")] //  Only admins can view work notes by staff
        public async Task<IActionResult> GetWorkNotesByStaffId(int staffId)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token.");

                var workNotes = await _workNoteService.GetWorkNotesByStaffId(staffId, email);

                if (workNotes == null || workNotes.Count == 0)
                    return NotFound("No work notes found for this staff member.");

                return Ok(workNotes);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving work notes by staff: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }
    }

}
