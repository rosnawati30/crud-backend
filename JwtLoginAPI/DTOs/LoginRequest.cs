using System.ComponentModel.DataAnnotations;

namespace JwtLoginAPI.DTOs
{
    public class LoginRequest
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }
    }
}
