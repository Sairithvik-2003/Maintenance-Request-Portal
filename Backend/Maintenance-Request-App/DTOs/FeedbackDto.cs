using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.DTOs
{
    public class FeedbackDto
    {
        [Required]
        public int RequestId { get; set; }

        [Required, Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }
    }
}
