using Maintenance_Request_App.Data;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Maintenance_Request_App.DataAccessLayer.Implementations
{
    public class WorkNoteRepository : IWorkNoteRepository
    {
        private readonly MaintenanceRequestDbContext _dbContext;

        public WorkNoteRepository(MaintenanceRequestDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AddWorkNote(WorkNote workNote)
        {
            try
            {
                await _dbContext.WorkNotes.AddAsync(workNote);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding work note: {ex.Message}");
                return false;
            }
        }

        public async Task<List<WorkNote>> GetWorkNotesByRequestId(int requestId)
        {
            try
            {
                return await _dbContext.WorkNotes
                    .Where(w => w.RequestId == requestId)
                    .Include(w => w.Staff) //  Load staff details
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching work notes: {ex.Message}");
                return new List<WorkNote>();
            }
        }

        public async Task<List<WorkNote>> GetWorkNotesByStaffId(int staffId)
        {
            try
            {
                return await _dbContext.WorkNotes
                    .Where(w => w.StaffId == staffId)
                    .Include(w => w.Staff) //  Ensures staff is loaded
                    .Include(w => w.Request)
                        .ThenInclude(r => r.Category) //  Load category details
                    .Include(w => w.Request)
                        .ThenInclude(r => r.Resident) //  Load resident details
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching work notes for staff: {ex.Message}");
                return new List<WorkNote>();
            }
        }
    }
}
