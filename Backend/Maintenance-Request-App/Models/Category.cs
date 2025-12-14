using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.Models
{


    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relationships
        public ICollection<MaintenanceRequest>? MaintenanceRequests { get; set; }
    }


}
