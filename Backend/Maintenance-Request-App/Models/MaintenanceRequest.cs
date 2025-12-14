using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.Models
{
    public class MaintenanceRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ResidentId { get; set; }

        [ForeignKey("ResidentId")]
        public User Resident { get; set; } = null!;

        //[Required]
        //public int CategoryId { get; set; }

        //[ForeignKey("CategoryId")]
        //public Category Category { get; set; } = null!;
        public int? CategoryId { get; set; } //  Made nullable to allow deletion
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [Required, StringLength(255)]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required, StringLength(20)]
        public string ApartmentNumber { get; set; } = null!;

        [Required]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? AssignedTo { get; set; }

        [ForeignKey("AssignedTo")]
        public User? AssignedStaff { get; set; }

        // Relationships
        public ICollection<WorkNote>? WorkNotes { get; set; }
        public Feedback? Feedback { get; set; }
    }
}



