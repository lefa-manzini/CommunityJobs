using System.ComponentModel.DataAnnotations;

namespace CommunityJobs.API.DTOs
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;


    }
}
