using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.DTOs
{
    public class UserDto
    {
        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public string Role { get; set; }
    }
}