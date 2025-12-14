using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.DTOs
{
    public class MaintenanceRequestUpdateDto
    {
        [Required]
        public int CategoryId { get; set; } //  Ensures category update is mandatory

        [Required, StringLength(255)]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required, StringLength(20)]
        public string ApartmentNumber { get; set; } = null!; //  Added apartment number for updates

    }
}
