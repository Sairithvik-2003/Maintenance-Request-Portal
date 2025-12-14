using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.DataAccessLayer.Interfaces
{
    public interface IMaintenanceRequestRepository
    {
        Task<MaintenanceRequest?> CreateRequest(MaintenanceRequest request);

        Task<List<MaintenanceRequest>> GetRequestsByResidentId(int residentId);

        Task<MaintenanceRequest?> GetRequestById(int requestId);
        Task<MaintenanceRequest?> UpdateRequest(MaintenanceRequest request);

        Task<MaintenanceRequest?> GetRequestForDeletion(int requestId);
        Task<bool> DeleteRequest(MaintenanceRequest request); //  New method to remove request from DB

        Task<List<MaintenanceRequest>> GetAllRequests(); //  New method for fetching all requests

        Task<List<MaintenanceRequest>> GetRequestsByCategory(int categoryId); //  Fetch requests by category

        Task<List<MaintenanceRequest>> GetRequestsByStatus(string status);

        Task<List<MaintenanceRequest>> GetRequestsByApartment(string apartmentNumber);

        Task<MaintenanceRequest?> GetRequestDetailsById(int requestId); //  Renamed to avoid conflicts
        Task<bool> AssignRequestToStaff(int requestId, int staffId);

        Task<MaintenanceRequest?> FindRequestById(int requestId); //  Ensure it's declared
        Task<bool> UpdateRequestStatus(int requestId, string newStatus); //  Status update method

        Task<List<MaintenanceRequest>> GetAssignedRequests(int staffId);

        Task<MaintenanceRequest?> FetchRequestById(int requestId); //  New method name
    }
}
