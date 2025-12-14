using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.BusinessLayer.Interfaces
{
    public interface IMaintenanceRequestService
    {
        Task<MaintenanceRequest?> SubmitRequest(MaintenanceRequestDto requestDto, string residentEmail);

        Task<List<MaintenanceRequestResponseDto>> GetResidentRequests(string residentEmail);

        Task<MaintenanceRequestResponseDto?> UpdateRequest(int requestId, string residentEmail, MaintenanceRequestUpdateDto updateDto);

        Task<bool> DeleteRequest(int requestId, string residentEmail);

        //Task<List<MaintenanceRequestResponseDto>> GetAllRequests();
        Task<List<AllRequestsResponseDto>> GetAllRequests();

        Task<List<AllRequestsResponseDto>> GetRequestsByCategory(int categoryId);

        Task<List<AllRequestsResponseDto>> GetRequestsByStatus(string status);

        Task<List<AllRequestsResponseDto>> GetRequestsByApartment(string apartmentNumber);

        Task<bool> AssignRequestToStaff(int requestId, int staffId);
        Task<MaintenanceRequest?> GetRequestDetailsById(int requestId); //  Renamed

        Task<bool> ChangeRequestStatus(int requestId, string newStatus, string userEmail);

        Task<List<AllRequestsResponseDto>> GetAssignedRequests(string staffEmail);

        Task<MaintenanceRequestResponseDto?> FetchRequestById(int requestId, string userEmail); //  New method name
    }
}
