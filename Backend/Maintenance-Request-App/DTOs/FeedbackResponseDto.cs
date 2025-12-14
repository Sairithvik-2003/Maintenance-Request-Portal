namespace Maintenance_Request_App.DTOs
{
    public class FeedbackResponseDto
    {
        public int Id { get; set; }
        public string RequestTitle { get; set; } = null!;
        public string ResidentName { get; set; } = null!;
        public int Rating { get; set; }
        public string Comment { get; set; } = "No comments provided"; //  Handles empty comments
        public DateTime CreatedAt { get; set; }
    }
}
