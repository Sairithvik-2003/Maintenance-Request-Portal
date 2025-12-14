using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.DTOs
{
    public class UserCreationRequestDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = null!;

        [Required, StringLength(50)]
        public string Password { get; set; } = null!;

        [Required]
        public string Role { get; set; } = null!; // "resident", "staff", or "admin"
    }
}
