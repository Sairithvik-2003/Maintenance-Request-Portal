using Maintenance_Request_App.Data;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Maintenance_Request_App.DataAccessLayer.Implementations
{
    public class ReportsRepository : IReportsRepository
    {
        private readonly MaintenanceRequestDbContext _dbContext;

        public ReportsRepository(MaintenanceRequestDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<MaintenanceRequestReportDto>> GetOverdueRequests()
        {
            try
            {
                var validStatuses = new List<string> { "Assigned", "Pending", "InProgress", "Cancelled" }; //  Explicitly define valid statuses

                return await _dbContext.MaintenanceRequests
                    .Include(m => m.Resident)
                    .Include(m => m.Category)
                    .Include(m => m.AssignedStaff)
                    .Include(m => m.WorkNotes)
                    .Include(m => m.Feedback)
                    .Where(r => validStatuses.Contains(r.Status)) //  Ensure only these statuses are included
                    .Where(r => r.CreatedAt < DateTime.UtcNow.AddDays(-7)) //  Overdue logic
                    .Select(r => new MaintenanceRequestReportDto
                    {
                        Id = r.Id,
                        ResidentId = r.ResidentId,
                        ResidentName = r.Resident != null ? r.Resident.Name : "Unknown Resident",
                        CategoryId = r.CategoryId,
                        CategoryName = r.Category != null ? r.Category.Name : "Uncategorised",
                        Title = r.Title,
                        Description = r.Description,
                        ApartmentNumber = r.ApartmentNumber,
                        Status = r.Status,
                        CreatedAt = r.CreatedAt,
                        UpdatedAt = r.UpdatedAt,
                        AssignedTo = r.AssignedTo,
                        AssignedStaffName = (r.AssignedTo == null &&
                                            validStatuses.Contains(r.Status))
                                             ? "Not Assigned" : r.AssignedStaff != null ? r.AssignedStaff.Name : "Not Assigned",
                        WorkNotes = r.WorkNotes != null ? r.WorkNotes.ToList() : new List<WorkNote>(),
                        Feedback = r.Feedback
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching overdue requests: {ex.Message}");
                return Enumerable.Empty<MaintenanceRequestReportDto>();
            }
        }


        public async Task<IEnumerable<MaintenanceRequestReportDto>> GetCompletedRequests()
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Include(m => m.Resident)
                    .Include(m => m.Category)
                    .Include(m => m.AssignedStaff)
                    .Include(m => m.WorkNotes)
                    .Include(m => m.Feedback)
                    .Where(r => r.Status.ToLower() == "completed")
                    .Select(r => new MaintenanceRequestReportDto
                    {
                        Id = r.Id,
                        ResidentId = r.ResidentId,
                        ResidentName = r.Resident != null ? r.Resident.Name : "Unknown Resident",
                        CategoryId = r.CategoryId,
                        CategoryName = r.Category != null ? r.Category.Name : "Uncategorised",
                        Title = r.Title,
                        Description = r.Description,
                        ApartmentNumber = r.ApartmentNumber,
                        Status = r.Status,
                        CreatedAt = r.CreatedAt,
                        UpdatedAt = r.UpdatedAt,
                        AssignedTo = r.AssignedTo,
                        AssignedStaffName = (r.AssignedTo == null &&
                                            (r.Status.ToLower() == "assigned" || r.Status.ToLower() == "pending" ||
                                             r.Status.ToLower() == "inprogress" || r.Status.ToLower() == "cancelled"))
                                             ? "Not Assigned" : r.AssignedStaff != null ? r.AssignedStaff.Name : "Not Assigned",
                        WorkNotes = r.WorkNotes != null ? r.WorkNotes.ToList() : new List<WorkNote>(),
                        Feedback = r.Feedback
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching completed requests: {ex.Message}");
                return Enumerable.Empty<MaintenanceRequestReportDto>();
            }
        }

        public async Task<object> GetDashboardSummary()
        {
            try
            {
                var validStatuses = new List<string> { "Assigned", "Pending", "InProgress", "Completed", "Cancelled" }; //  Explicitly define valid statuses

                var requests = await _dbContext.MaintenanceRequests
                    .Where(r => validStatuses.Contains(r.Status)) //  Ensure only valid statuses are included
                    .ToListAsync(); //  Fetch all requests in one query

                int totalRequests = requests.Count;
                int completedRequests = requests.Count(r => r.Status == "Completed");
                int overdueRequests = requests.Count(r => r.Status != "Completed" && r.CreatedAt < DateTime.UtcNow.AddDays(-7));
                int pendingRequests = requests.Count(r => r.Status == "Pending");
                int inProgressRequests = requests.Count(r => r.Status == "InProgress");
                int assignedRequests = requests.Count(r => r.Status == "Assigned");
                int cancelledRequests = requests.Count(r => r.Status == "Cancelled");

                return new
                {
                    TotalRequests = totalRequests,
                    CompletedRequests = completedRequests,
                    OverdueRequests = overdueRequests,
                    PendingRequests = pendingRequests,
                    InProgressRequests = inProgressRequests,
                    AssignedRequests = assignedRequests, //  Added Assigned count
                    CancelledRequests = cancelledRequests //  Added Cancelled count
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching dashboard summary: {ex.Message}");
                return new { Error = "Failed to retrieve summary." };
            }
        }

    }
}
