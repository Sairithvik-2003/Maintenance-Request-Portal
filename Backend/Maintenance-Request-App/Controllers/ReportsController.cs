using Maintenance_Request_App.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maintenance_Request_App.Controllers
{
    [Authorize(Roles = "admin")] //  Admin-only access
    [ApiController]
    [Route("api/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsService _reportsService;

        public ReportsController(IReportsService reportsService)
        {
            _reportsService = reportsService;
        }

        [Authorize(Roles = "admin")] //  Secure role-based access for admins only
        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdueRequests()
        {
            try
            {
                var overdueRequests = await _reportsService.GetOverdueRequests();
                return Ok(overdueRequests);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching overdue requests: {ex.Message}");
                return StatusCode(500, "Internal server error while retrieving overdue requests.");
            }
        }

        [Authorize(Roles = "admin")] //  Secure role-based access for admins only
        [HttpGet("completed")]
        public async Task<IActionResult> GetCompletedRequests()
        {
            try
            {
                var completedRequests = await _reportsService.GetCompletedRequests();
                return Ok(completedRequests);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching completed requests: {ex.Message}");
                return StatusCode(500, "Internal server error while retrieving completed requests.");
            }
        }

        [Authorize(Roles = "admin")] //  Secure role-based access for admins only
        [HttpGet("summary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            try
            {
                var summary = await _reportsService.GetDashboardSummary();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching dashboard summary: {ex.Message}");
                return StatusCode(500, "Internal server error while retrieving dashboard summary.");
            }
        }

    }

}
