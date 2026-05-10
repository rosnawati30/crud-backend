using System.ComponentModel.DataAnnotations;

namespace JwtLoginAPI.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string Email { get; set; }
        public string FullName  { get; set; }
        public string Role { get; set; } = "user";

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string NoTlp { get; set; }

    }
}
