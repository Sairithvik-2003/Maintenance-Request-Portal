using Maintenance_Request_App.Data;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Maintenance_Request_App.DataAccessLayer.Implementations
{
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly MaintenanceRequestDbContext _dbContext;

        public FeedbackRepository(MaintenanceRequestDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> SubmitFeedback(Feedback feedback)
        {
            try
            {
                await _dbContext.Feedbacks.AddAsync(feedback);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error submitting feedback: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Feedback>> GetFeedbackByResidentId(int residentId)
        {
            try
            {
                return await _dbContext.Feedbacks
                    .Where(f => f.ResidentId == residentId)
                    .Include(f => f.Request)
                    .OrderByDescending(f => f.CreatedAt) //  Sorting by latest feedback first
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching feedback: {ex.Message}");
                return new List<Feedback>();
            }
        }

        public async Task<Feedback?> GetFeedbackByRequestId(int requestId)
        {
            try
            {
                return await _dbContext.Feedbacks
                    .Include(f => f.Request)  //  Load maintenance request details
                    .Include(f => f.Resident) //  Load resident details
                    .FirstOrDefaultAsync(f => f.RequestId == requestId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching feedback for request: {ex.Message}");
                return null;
            }
        }
    }
}
