using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.DTOs
{
    public class CategoryUpdateDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = null!;
    }
}
