using System.ComponentModel.DataAnnotations;

namespace Maintenance_Request_App.DTOs
{
    public class LoginRequestDto
    {
        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = null!;

        [Required, StringLength(50)]
        public string Password { get; set; } = null!;
    }
}
