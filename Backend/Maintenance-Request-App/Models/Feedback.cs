using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.Models
{


    public class Feedback
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RequestId { get; set; }

        [ForeignKey("RequestId")]
        public MaintenanceRequest Request { get; set; } = null!;

        [Required]
        public int ResidentId { get; set; }

        [ForeignKey("ResidentId")]
        public User Resident { get; set; } = null!;

        [Required, Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }


}
