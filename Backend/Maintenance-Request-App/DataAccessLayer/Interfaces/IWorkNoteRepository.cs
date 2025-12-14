using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.DataAccessLayer.Interfaces
{
    public interface IWorkNoteRepository
    {
        Task<bool> AddWorkNote(WorkNote workNote);

        Task<List<WorkNote>> GetWorkNotesByRequestId(int requestId);

        Task<List<WorkNote>> GetWorkNotesByStaffId(int staffId);
    }
}
