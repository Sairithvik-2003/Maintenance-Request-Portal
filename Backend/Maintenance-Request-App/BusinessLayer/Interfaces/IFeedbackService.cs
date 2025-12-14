using Maintenance_Request_App.DTOs;

namespace Maintenance_Request_App.BusinessLayer.Interfaces
{
    public interface IFeedbackService
    {
        Task<bool> SubmitFeedback(int requestId, int rating, string comment, string residentEmail);

        Task<List<ResidentFeedbackResponseDto>> GetFeedbackByResidentEmail(string residentEmail);

        Task<FeedbackResponseDto?> GetFeedbackByRequestId(int requestId, string userEmail);
    }
}
