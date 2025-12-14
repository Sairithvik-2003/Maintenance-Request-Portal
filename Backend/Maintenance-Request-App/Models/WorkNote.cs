using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.Models
{


    public class WorkNote
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RequestId { get; set; }

        [ForeignKey("RequestId")]
        public MaintenanceRequest Request { get; set; } = null!;

        [Required]
        public int StaffId { get; set; }

        [ForeignKey("StaffId")]
        public User Staff { get; set; } = null!;

        [Required]
        public string Note { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }


}
