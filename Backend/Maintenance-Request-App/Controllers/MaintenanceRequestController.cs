using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Maintenance_Request_App.Controllers
{
    [Route("api/requests")]
    [ApiController]
    public class MaintenanceRequestController : ControllerBase
    {
        private readonly IMaintenanceRequestService _requestService;

        public MaintenanceRequestController(IMaintenanceRequestService requestService)
        {
            _requestService = requestService;
        }

        [HttpPost]
        [Authorize(Roles = "resident")] //  Only residents can create requests
        public async Task<IActionResult> SubmitRequest([FromBody] MaintenanceRequestDto requestDto)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email); //  Get logged-in user email
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token."); //  Security check

                var request = await _requestService.SubmitRequest(requestDto, email);

                if (request == null)
                    return BadRequest("Failed to create request.");

                var responseDto = new MaintenanceRequestResponseDto
                {
                    Id = request.Id,
                    Title = request.Title,
                    CategoryName = request.Category != null ? request.Category.Name : "Uncategorized",
                    ApartmentNumber = request.ApartmentNumber,
                    Status = request.Status,
                    CreatedAt = request.CreatedAt
                };

                return CreatedAtAction(nameof(SubmitRequest), new { id = request.Id }, responseDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error submitting request: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet("my")]
        [Authorize(Roles = "resident")] //  Only residents can access their requests
        public async Task<IActionResult> GetResidentRequests()
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email); //  Get logged-in user email
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token."); //  Security check

                var requests = await _requestService.GetResidentRequests(email);

                if (requests == null || requests.Count == 0)
                    return NotFound("No requests found.");

                return Ok(requests);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving resident requests: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "resident")] //  Only residents can update requests
        public async Task<IActionResult> UpdateRequest(int id, [FromBody] MaintenanceRequestUpdateDto updateDto)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email); //  Get logged-in user email
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token."); //  Security check

                var updatedRequest = await _requestService.UpdateRequest(id, email, updateDto);

                if (updatedRequest == null)
                    return BadRequest("Failed to update request.");

                return Ok(updatedRequest); //  Apartment number now included in response
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating request: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "resident")] //  Only residents can delete requests
        public async Task<IActionResult> DeleteRequest(int id)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email); //  Get logged-in user email
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token."); //  Security check

                var success = await _requestService.DeleteRequest(id, email);

                if (!success)
                    return BadRequest("Failed to delete request.");

                return Ok("Request successfully deleted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting request: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet]
        [Authorize(Roles = "admin")] //  Admin-only access
        public async Task<IActionResult> GetAllRequests()
        {
            try
            {
                var requests = await _requestService.GetAllRequests();

                if (requests == null || !requests.Any())
                    return NotFound("No maintenance requests found.");

                return Ok(requests);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching maintenance requests: {ex.Message}");
                return StatusCode(500, "Internal server error. Please try again.");
            }
        }

        [HttpGet("category/{categoryId}")]
        [Authorize(Roles = "admin")] //  Restricts access to Admins ONLY
        public async Task<IActionResult> GetRequestsByCategory(int categoryId)
        {
            try
            {
                var requests = await _requestService.GetRequestsByCategory(categoryId);

                if (requests == null || !requests.Any())
                    return NotFound("No maintenance requests found for this category.");

                return Ok(requests);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching maintenance requests by category: {ex.Message}");
                return StatusCode(500, "Internal server error. Please try again.");
            }
        }


        //[HttpGet("status/{status}")]
        //[Authorize(Roles = "admin")] //  Admin-only access
        //public async Task<IActionResult> GetRequestsByStatus(string status)
        //{
        //    try
        //    {
        //        var requests = await _requestService.GetRequestsByStatus(status);

        //        if (requests == null || !requests.Any())
        //            return NotFound("No maintenance requests found for the given status.");

        //        return Ok(requests);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error fetching maintenance requests by status: {ex.Message}");
        //        return StatusCode(500, "Internal server error. Please try again.");
        //    }
        //}
        [HttpGet("status/{status}")]
        [Authorize(Roles = "admin")] //  Admin-only access
        public async Task<IActionResult> GetRequestsByStatus(string status)
        {
            try
            {
                var requests = await _requestService.GetRequestsByStatus(status);

                if (requests == null || !requests.Any())
                    return NotFound("No maintenance requests found for the given status.");

                return Ok(requests);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching maintenance requests by status: {ex.Message}");
                return BadRequest(ex.Message); //  Return validation message correctly
            }
        }


        [HttpGet("apartment/{apartmentNumber}")]
        [Authorize(Roles = "admin")] //  Admin-only access
        public async Task<IActionResult> GetRequestsByApartment(string apartmentNumber)
        {
            try
            {
                var requests = await _requestService.GetRequestsByApartment(apartmentNumber);

                if (requests == null || !requests.Any())
                    return NotFound("No maintenance requests found for the given apartment.");

                return Ok(requests);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching maintenance requests by apartment: {ex.Message}");
                return StatusCode(500, "Internal server error. Please try again.");
            }
        }


        //[HttpPut("{id}/assign/{staffId}")]
        //[Authorize(Roles = "admin")] //  Admin-only access
        //public async Task<IActionResult> AssignRequestToStaff(int id, int staffId)
        //{
        //    try
        //    {
        //        var success = await _requestService.AssignRequestToStaff(id, staffId);

        //        if (!success)
        //        {
        //            return BadRequest("Failed to assign request to staff.");
        //        }
        //        else
        //        {
        //            return Ok("Request successfully assigned.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error assigning request to staff: {ex.Message}");
        //        return StatusCode(500, "Internal server error. Please try again.");
        //    }
        //}
        [HttpPut("{id}/assign/{staffId}")]
        [Authorize(Roles = "admin")] //  Admin-only access
        public async Task<IActionResult> AssignRequestToStaff(int id, int staffId)
        {
            try
            {
                var success = await _requestService.AssignRequestToStaff(id, staffId);

                if (!success)
                {
                    return BadRequest("Failed to assign request to staff.");
                }
                else
                {
                    return Ok("Request successfully assigned.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning request to staff: {ex.Message}");
                return StatusCode(500, "Internal server error. Please try again.");
            }
        }


        //[HttpPut("{id}/status")]
        //[Authorize(Roles = "admin, staff")] //  Only Admin or Assigned Staff can update status
        //public async Task<IActionResult> ChangeRequestStatus(int id, [FromBody] string newStatus)
        //{
        //    try
        //    {
        //        var email = User.FindFirstValue(ClaimTypes.Email);
        //        if (string.IsNullOrEmpty(email))
        //            return Unauthorized("Invalid token.");

        //        if (string.IsNullOrWhiteSpace(newStatus))
        //            return BadRequest("Status value cannot be empty.");

        //        newStatus = newStatus.ToLower(); //  Convert to lowercase before validation

        //        var validStatuses = new List<string> { "pending", "in progress", "completed", "cancelled" };
        //        if (!validStatuses.Contains(newStatus))
        //            return BadRequest("Invalid status value.");

        //        var success = await _requestService.ChangeRequestStatus(id, newStatus, email);

        //        if (!success)
        //            return BadRequest("Failed to update request status.");

        //        return Ok("Request status successfully updated.");
        //    }
        //    catch (InvalidOperationException)
        //    {
        //        return BadRequest("Request status has been 'Completed' for more than a day and cannot be changed.");
        //    }
        //    catch (UnauthorizedAccessException)
        //    {
        //        return Forbid();
        //    }
        //    catch (KeyNotFoundException)
        //    {
        //        return NotFound("Request not found.");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error updating request status: {ex.Message}");
        //        return StatusCode(500, "Internal server error. Please try again.");
        //    }
        //}

        //---------------------

        //[HttpPut("{id}/status")]
        //[Authorize(Roles = "admin, staff")] //  Only Admin or Assigned Staff can update status
        //public async Task<IActionResult> ChangeRequestStatus(int id, [FromBody] string newStatus)
        //{
        //    try
        //    {
        //        var email = User.FindFirstValue(ClaimTypes.Email);
        //        if (string.IsNullOrEmpty(email))
        //            return Unauthorized("Invalid token.");

        //        if (string.IsNullOrWhiteSpace(newStatus))
        //            return BadRequest("Status value cannot be empty.");

        //        newStatus = newStatus.ToLower(); //  Convert to lowercase before validation

        //        var validStatuses = new List<string> { "pending", "in progress", "completed", "cancelled" };
        //        if (!validStatuses.Contains(newStatus))
        //            return BadRequest("Invalid status value.");

        //        var success = await _requestService.ChangeRequestStatus(id, newStatus, email);

        //        if (!success)
        //            return BadRequest("Failed to update request status.");

        //        return Ok(new { message = "Request status successfully updated.", assignedTo = newStatus.ToLower() == "cancelled" ? "Not Assigned" : "Staff Assigned" });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error updating request status: {ex.Message}");
        //        return StatusCode(500, "Internal server error. Please try again.");
        //    }
        //}
        [HttpPut("{id}/status")]
        [Authorize(Roles = "admin, staff")] //  Only Admin or Assigned Staff can update status
        public async Task<IActionResult> ChangeRequestStatus(int id, [FromBody] string newStatus)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token.");

                if (string.IsNullOrWhiteSpace(newStatus))
                    return BadRequest("Status value cannot be empty.");

                var success = await _requestService.ChangeRequestStatus(id, newStatus, email);

                if (!success)
                    return BadRequest("Failed to update request status.");
                else
                    return Ok(new { message = "Request status successfully updated.", assignedTo = newStatus.ToLower() == "cancel" ? "Not Assigned" : "Staff Assigned" });
            }
            catch (ArgumentException ex) //  Handle invalid status input
            {
                Console.WriteLine($"Validation error: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (UnauthorizedAccessException ex) //  Handle unauthorized access
            {
                Console.WriteLine($"Authorization error: {ex.Message}");
                return Forbid();
            }
            catch (InvalidOperationException ex) //  Handle completed status restriction
            {
                Console.WriteLine($"Operation error: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex) //  Handle unexpected errors
            {
                Console.WriteLine($"Error updating request status: {ex.Message}");
                return StatusCode(500, "Internal server error. Please try again.");
            }
        }



        [HttpGet("assigned")]
        [Authorize(Roles = "staff")] //  Only staff can view assigned requests
        public async Task<IActionResult> GetAssignedRequests()
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token.");

                var requests = await _requestService.GetAssignedRequests(email);

                if (requests == null || requests.Count == 0)
                    return NotFound("No assigned maintenance requests found.");

                return Ok(requests);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving assigned requests: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [Authorize(Roles = "admin, staff")] //  Secure role-based access
        [HttpGet("{id}")]
        public async Task<IActionResult> FetchRequestById(int id) //  New method name
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(email))
                {
                    return Unauthorized("Invalid token.");
                }

                var request = await _requestService.FetchRequestById(id, email);

                if (request == null)
                {
                    return NotFound($"No maintenance request found with ID {id}."); //  Only return Not Found if request doesn't exist
                }

                return Ok(request);
            }
            catch (UnauthorizedAccessException ex) //  Handle unauthorized access
            {
                Console.WriteLine($"Authorization error: {ex.Message}");
                return Forbid(); //  Return Forbidden instead of allowing access
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching request by ID: {ex.Message}");
                return StatusCode(500, "Internal server error while retrieving request details.");
            }
        }


    }
}
