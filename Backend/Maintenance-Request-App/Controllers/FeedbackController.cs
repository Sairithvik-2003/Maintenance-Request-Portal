using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Maintenance_Request_App.Controllers
{
    [Route("api/feedback")]
    [ApiController]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;

        public FeedbackController(IFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        [HttpPost]
        [Authorize(Roles = "resident")] //  Only residents can submit feedback
        public async Task<IActionResult> SubmitFeedback([FromBody] FeedbackDto feedbackDto)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token.");

                var success = await _feedbackService.SubmitFeedback(feedbackDto.RequestId, feedbackDto.Rating, feedbackDto.Comment, email);

                if (!success)
                    return BadRequest("Failed to submit feedback.");

                return Ok("Feedback submitted successfully.");
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Maintenance request not found.");
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Feedback can only be given for completed requests.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error submitting feedback: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet("my")]
        [Authorize(Roles = "resident")] //  Only residents can view their feedback
        public async Task<IActionResult> GetMyFeedback()
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token.");

                var feedbackList = await _feedbackService.GetFeedbackByResidentEmail(email);

                if (feedbackList == null || feedbackList.Count == 0)
                    return NotFound("No feedback found for your requests.");

                return Ok(feedbackList);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving resident feedback: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpGet("request/{requestId}")]
        [Authorize(Roles = "admin, staff")] //  Only Admin & Assigned Staff can view feedback
        public async Task<IActionResult> GetFeedbackByRequestId(int requestId)
        {
            try
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(email))
                    return Unauthorized("Invalid token.");

                var feedback = await _feedbackService.GetFeedbackByRequestId(requestId, email);

                if (feedback == null)
                    return NotFound("No feedback found for this request.");

                return Ok(feedback);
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
                Console.WriteLine($"Error retrieving feedback for request: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }
    }
}
