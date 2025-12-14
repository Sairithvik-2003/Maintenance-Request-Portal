namespace Maintenance_Request_App.DTOs
{
    public class ResidentFeedbackResponseDto
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public string RequestTitle { get; set; } = null!;
        public int Rating { get; set; }
        public string Comment { get; set; } = "No comments provided";
        public DateTime CreatedAt { get; set; }
    }
}
