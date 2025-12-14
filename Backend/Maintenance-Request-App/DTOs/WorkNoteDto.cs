using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.DTOs
{
    public class WorkNoteDto
    {
        [Required]
        public int RequestId { get; set; }

        [Required, StringLength(500)]
        public string Note { get; set; } = null!;
    }
}
