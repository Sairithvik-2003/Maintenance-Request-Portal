using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.DTOs
{
    public class MaintenanceRequestDto
    {
        [Required] 
        public int CategoryId { get; set; }

        [Required, StringLength(255)]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required, StringLength(20)]
        public string ApartmentNumber { get; set; } = null!;
    }
}
