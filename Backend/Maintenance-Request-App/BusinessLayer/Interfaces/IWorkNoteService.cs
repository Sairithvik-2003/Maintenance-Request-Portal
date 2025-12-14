using Maintenance_Request_App.DTOs;

namespace Maintenance_Request_App.BusinessLayer.Interfaces
{
    public interface IWorkNoteService
    {
        Task<bool> AddWorkNote(int requestId, string note, string staffEmail);

        Task<List<WorkNoteResponseDto>> GetWorkNotesByRequestId(int requestId, string staffEmail);

        Task<List<WorkNoteStaffResponseDto>> GetWorkNotesByStaffId(int staffId, string adminEmail);
    }
}
