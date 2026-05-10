using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace JwtLoginAPI.DTOs
{
    public class UpdateUserRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string? NewPassword { get; set; }
        public string FullName  { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public string NoTlp { get; set; }
    }
}
