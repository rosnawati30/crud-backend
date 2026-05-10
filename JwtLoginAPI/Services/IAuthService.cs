using JwtLoginAPI.DTOs;
using JwtLoginAPI.Models;

namespace JwtLoginAPI.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> Login(LoginRequest request);
        Task<RegisterResponse?> Register(RegisterRequest request);
        string GenerateJwt(User user);
        bool VerifyPassword(string password, string passwordHash);
    }
}
