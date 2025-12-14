using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.BusinessLayer.Implementations
{
    public class WorkNoteService : IWorkNoteService
    {
        private readonly IWorkNoteRepository _workNoteRepository;
        private readonly IMaintenanceRequestRepository _requestRepository;
        private readonly IUserRepository _userRepository;

        public WorkNoteService(IWorkNoteRepository workNoteRepository, IMaintenanceRequestRepository requestRepository, IUserRepository userRepository)
        {
            _workNoteRepository = workNoteRepository;
            _requestRepository = requestRepository;
            _userRepository = userRepository;
        }

        public async Task<bool> AddWorkNote(int requestId, string note, string staffEmail)
        {
            try
            {
                var request = await _requestRepository.FindRequestById(requestId);
                if (request == null)
                    throw new KeyNotFoundException("Request not found.");

                var staff = await _userRepository.GetActiveUserByEmail(staffEmail);
                if (staff == null || staff.Role.ToLower() != "staff" || request.AssignedTo != staff.Id)
                    throw new UnauthorizedAccessException("Unauthorized. Only assigned staff can add work notes.");

                var workNote = new WorkNote
                {
                    RequestId = requestId,
                    StaffId = staff.Id,
                    Note = note,
                    CreatedAt = DateTime.UtcNow
                };

                return await _workNoteRepository.AddWorkNote(workNote);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding work note: {ex.Message}");
                return false;
            }
        }

        public async Task<List<WorkNoteResponseDto>> GetWorkNotesByRequestId(int requestId, string staffEmail)
        {
            try
            {
                var staff = await _userRepository.GetActiveUserByEmail(staffEmail);
                if (staff == null || staff.Role.ToLower() != "staff")
                    throw new UnauthorizedAccessException("Unauthorized access.");

                var request = await _requestRepository.FindRequestById(requestId);
                if (request == null || request.AssignedTo != staff.Id)
                    throw new UnauthorizedAccessException("You are not authorized to view work notes for this request.");

                var workNotes = await _workNoteRepository.GetWorkNotesByRequestId(requestId);

                return workNotes.Select(note => new WorkNoteResponseDto
                {
                    Id = note.Id,
                    StaffName = note.Staff.Name,
                    Note = note.Note,
                    CreatedAt = note.CreatedAt
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving work notes: {ex.Message}");
                return new List<WorkNoteResponseDto>();
            }
        }

        public async Task<List<WorkNoteStaffResponseDto>> GetWorkNotesByStaffId(int staffId, string adminEmail)
        {
            try
            {
                var admin = await _userRepository.GetActiveUserByEmail(adminEmail);
                if (admin == null || admin.Role.ToLower() != "admin")
                    throw new UnauthorizedAccessException("Unauthorized access.");

                var workNotes = await _workNoteRepository.GetWorkNotesByStaffId(staffId);

                return workNotes.Select(note => new WorkNoteStaffResponseDto
                {
                    Id = note.Id,
                    RequestId = note.Request.Id,
                    RequestTitle = note.Request.Title,
                    CategoryName = note.Request.Category != null ? note.Request.Category.Name : "Uncategorized",
                    ResidentName = note.Request.Resident != null ? note.Request.Resident.Name : "Unknown Resident",
                    StaffName = note.Staff != null ? note.Staff.Name : "Unknown Staff", //  Prevent null reference exception
                    Note = note.Note,
                    CreatedAt = note.CreatedAt
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving work notes by staff: {ex.Message}");
                return new List<WorkNoteStaffResponseDto>();
            }
        }
    }
}
