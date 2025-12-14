using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [Required, StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        [Required]
        public string Role { get; set; } = null!; // 'resident', 'staff', 'admin'

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relationships
        public ICollection<MaintenanceRequest>? MaintenanceRequests { get; set; }
        public ICollection<WorkNote>? WorkNotes { get; set; }
        public ICollection<Feedback>? Feedbacks { get; set; }
    }


}
