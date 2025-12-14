using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.DataAccessLayer.Interfaces
{
    public interface IFeedbackRepository
    {
        Task<bool> SubmitFeedback(Feedback feedback);

        Task<List<Feedback>> GetFeedbackByResidentId(int residentId);

        Task<Feedback?> GetFeedbackByRequestId(int requestId);
    }
}
