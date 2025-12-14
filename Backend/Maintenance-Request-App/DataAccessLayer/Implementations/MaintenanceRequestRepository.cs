using Maintenance_Request_App.Data;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Maintenance_Request_App.DataAccessLayer.Implementations
{
    public class MaintenanceRequestRepository : IMaintenanceRequestRepository
    {
        private readonly MaintenanceRequestDbContext _dbContext;

        public MaintenanceRequestRepository(MaintenanceRequestDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<MaintenanceRequest?> CreateRequest(MaintenanceRequest request)
        {
            try
            {
                _dbContext.MaintenanceRequests.Add(request);
                await _dbContext.SaveChangesAsync();
                return request;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating maintenance request: {ex.Message}");
                return null;
            }
        }

        public async Task<List<MaintenanceRequest>> GetRequestsByResidentId(int residentId)
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Where(r => r.ResidentId == residentId)
                    .Include(r => r.Category)  //  Load category details
                    .Include(r => r.AssignedStaff) //  Load assigned staff details
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching resident requests: {ex.Message}");
                return new List<MaintenanceRequest>(); //  Return empty list if an error occurs
            }
        }

        public async Task<MaintenanceRequest?> GetRequestById(int requestId)
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Include(r => r.Category) //  Ensure category is loaded
                    .FirstOrDefaultAsync(r => r.Id == requestId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching request by ID: {ex.Message}");
                return null;
            }
        }
        public async Task<MaintenanceRequest?> UpdateRequest(MaintenanceRequest request)
        {
            try
            {
                _dbContext.MaintenanceRequests.Update(request);
                await _dbContext.SaveChangesAsync();
                return request;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating maintenance request: {ex.Message}");
                return null;
            }
        }

        public async Task<MaintenanceRequest?> GetRequestForDeletion(int requestId)
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Where(r => r.Id == requestId && r.Status.ToLower() == "pending") //  Fetch only pending requests
                    .Select(r => new MaintenanceRequest
                    {
                        Id = r.Id,
                        ResidentId = r.ResidentId,
                        Status = r.Status,
                        ApartmentNumber = r.ApartmentNumber,
                        Description = r.Description ?? "No description available." //  Prevents NULL issues
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching request for deletion: {ex.Message}");
                return null;
            }
        }
        public async Task<bool> DeleteRequest(MaintenanceRequest request)
        {
            try
            {
                _dbContext.MaintenanceRequests.Remove(request); //  Permanently delete request
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting request: {ex.Message}");
                return false;
            }
        }

        public async Task<List<MaintenanceRequest>> GetAllRequests()
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Include(r => r.Category) //  Ensure category is loaded
                    .Include(r => r.Resident) //  Load resident details
                    .Include(r => r.AssignedStaff) //  Fix: Load assigned staff details
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching all requests: {ex.Message}");
                return new List<MaintenanceRequest>();
            }
        }

        public async Task<List<MaintenanceRequest>> GetRequestsByCategory(int categoryId)
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Include(r => r.Category)  //  Load category details
                    .Include(r => r.Resident)  //  Load resident details
                    .Include(r => r.AssignedStaff)  //  Load assigned staff details
                    .Where(r => r.CategoryId == categoryId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching requests by category: {ex.Message}");
                return new List<MaintenanceRequest>();
            }
        }

        public async Task<List<MaintenanceRequest>> GetRequestsByStatus(string status)
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Include(r => r.Category)  //  Load category details
                    .Include(r => r.Resident)  //  Load resident details
                    .Include(r => r.AssignedStaff)  //  Load assigned staff details
                    .Where(r => r.Status.ToLower() == status.ToLower())
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching requests by status: {ex.Message}");
                return new List<MaintenanceRequest>();
            }
        }

        public async Task<List<MaintenanceRequest>> GetRequestsByApartment(string apartmentNumber)
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Include(r => r.Category)  //  Load category details
                    .Include(r => r.Resident)  //  Load resident details
                    .Include(r => r.AssignedStaff)  //  Load assigned staff details
                    .Where(r => r.ApartmentNumber == apartmentNumber)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching requests by apartment: {ex.Message}");
                return new List<MaintenanceRequest>();
            }
        }


        //  Implementation for GetRequestDetailsById
        public async Task<MaintenanceRequest?> GetRequestDetailsById(int requestId)
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Include(r => r.Category)
                    .Include(r => r.AssignedStaff)
                    .FirstOrDefaultAsync(r => r.Id == requestId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching request by ID: {ex.Message}");
                return null;
            }
        }
        public async Task<bool> AssignRequestToStaff(int requestId, int staffId)
        {
            try
            {
                var request = await _dbContext.MaintenanceRequests.FirstOrDefaultAsync(r => r.Id == requestId);

                if (request == null)
                {
                    throw new Exception("Request not found.");
                }
                else if (request.Status.ToLower() == "completed" && request.AssignedTo == null) //  Check if completed & staff is null
                {
                    throw new Exception("Request is completed, but no assigned staff exists. The previous staff account may have been deleted.");
                }
                else if (request.AssignedTo.HasValue)
                {
                    throw new Exception("Request is already assigned.");
                }
                else
                {
                    request.AssignedTo = staffId;
                    request.Status = "Assigned";

                    await _dbContext.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning request: {ex.Message}");
                return false;
            }
        }


        //  Implementation for FindRequestById
        public async Task<MaintenanceRequest?> FindRequestById(int requestId)
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Include(r => r.AssignedStaff) //  Load assigned staff details
                    .FirstOrDefaultAsync(r => r.Id == requestId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching request by ID: {ex.Message}");
                return null;
            }
        }
       
        public async Task<bool> UpdateRequestStatus(int requestId, string newStatus)
        {
            try
            {
                var request = await _dbContext.MaintenanceRequests.FirstOrDefaultAsync(r => r.Id == requestId);

                if (request == null)
                    throw new KeyNotFoundException("Request not found.");

                //  Store status with first letter capitalized
                request.Status = char.ToUpper(newStatus[0]) + newStatus.Substring(1).ToLower();
                request.UpdatedAt = DateTime.UtcNow; //  Update timestamp

                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating request status: {ex.Message}");
                throw new Exception("Failed to update request status. Please try again.");
            }
        }

        public async Task<List<MaintenanceRequest>> GetAssignedRequests(int staffId)
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Where(r => r.AssignedTo == staffId) //  Filter by assigned staff ID
                    .Include(r => r.Category)           //  Load category details
                    .Include(r => r.Resident)           //  Load resident details
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching assigned requests: {ex.Message}");
                return new List<MaintenanceRequest>();
            }
        }

        public async Task<MaintenanceRequest?> FetchRequestById(int requestId) //  New method name
        {
            try
            {
                return await _dbContext.MaintenanceRequests
                    .Include(r => r.Category)
                    .Include(r => r.AssignedStaff)
                    .Include(r => r.Resident)
                    .Include(r => r.WorkNotes)
                    .Include(r => r.Feedback)
                    .FirstOrDefaultAsync(r => r.Id == requestId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching request by ID: {ex.Message}");
                return null;
            }
        }

    }
}
