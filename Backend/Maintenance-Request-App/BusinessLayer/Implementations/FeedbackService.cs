using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.BusinessLayer.Implementations
{
    public class FeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepository _feedbackRepository;
        private readonly IMaintenanceRequestRepository _requestRepository;
        private readonly IUserRepository _userRepository;

        public FeedbackService(IFeedbackRepository feedbackRepository, IMaintenanceRequestRepository requestRepository, IUserRepository userRepository)
        {
            _feedbackRepository = feedbackRepository;
            _requestRepository = requestRepository;
            _userRepository = userRepository;
        }

        public async Task<bool> SubmitFeedback(int requestId, int rating, string comment, string residentEmail)
        {
            try
            {
                var resident = await _userRepository.GetActiveUserByEmail(residentEmail);
                if (resident == null || resident.Role.ToLower() != "resident")
                    throw new UnauthorizedAccessException("Unauthorized access.");

                var request = await _requestRepository.FindRequestById(requestId);
                if (request == null || request.ResidentId != resident.Id)
                    throw new KeyNotFoundException("Request not found or unauthorized.");

                if (request.Status.ToLower() != "completed")
                    throw new InvalidOperationException("Feedback can only be given for completed requests.");

                var feedback = new Feedback
                {
                    RequestId = requestId,
                    ResidentId = resident.Id,
                    Rating = rating,
                    Comment = comment,
                    CreatedAt = DateTime.UtcNow
                };

                return await _feedbackRepository.SubmitFeedback(feedback);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error submitting feedback: {ex.Message}");
                return false;
            }
        }

        public async Task<List<ResidentFeedbackResponseDto>> GetFeedbackByResidentEmail(string residentEmail)
        {
            try
            {
                var resident = await _userRepository.GetActiveUserByEmail(residentEmail);
                if (resident == null || resident.Role.ToLower() != "resident")
                    throw new UnauthorizedAccessException("Unauthorized access.");

                var feedbackList = await _feedbackRepository.GetFeedbackByResidentId(resident.Id);

                return feedbackList.Select(feedback => new ResidentFeedbackResponseDto
                {
                    Id = feedback.Id,
                    RequestId = feedback.Request.Id,
                    RequestTitle = feedback.Request.Title,
                    Rating = feedback.Rating,
                    Comment = !string.IsNullOrWhiteSpace(feedback.Comment) ? feedback.Comment : "No comments provided by resident", //  Fixed issue
                    CreatedAt = feedback.CreatedAt
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving resident feedback: {ex.Message}");
                return new List<ResidentFeedbackResponseDto>();
            }
        }

        public async Task<FeedbackResponseDto?> GetFeedbackByRequestId(int requestId, string userEmail)
        {
            try
            {
                var user = await _userRepository.GetActiveUserByEmail(userEmail);
                if (user == null)
                    throw new UnauthorizedAccessException("Unauthorized access.");

                var request = await _requestRepository.FindRequestById(requestId);
                if (request == null)
                    throw new KeyNotFoundException("Request not found.");

                //  Allow access to Admin or Assigned Staff only
                if (user.Role.ToLower() != "admin" && (request.AssignedTo == null || request.AssignedTo != user.Id))
                    throw new UnauthorizedAccessException("You are not authorized to view feedback for this request.");

                var feedback = await _feedbackRepository.GetFeedbackByRequestId(requestId);
                if (feedback == null)
                    return null;

                return new FeedbackResponseDto
                {
                    Id = feedback.Id,
                    RequestTitle = feedback.Request.Title,
                    ResidentName = feedback.Resident.Name,
                    Rating = feedback.Rating,
                    Comment = !string.IsNullOrWhiteSpace(feedback.Comment) ? feedback.Comment : "No comments provided",
                    CreatedAt = feedback.CreatedAt
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving feedback for request: {ex.Message}");
                return null;
            }
        }
    }
}
