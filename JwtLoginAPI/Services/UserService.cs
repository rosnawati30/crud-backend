using System.ComponentModel.DataAnnotations;
using JwtLoginAPI.Data;
using JwtLoginAPI.DTOs;
using JwtLoginAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JwtLoginAPI.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserResponse>> GetAll()
        {
            return await _context.Users
                .Where(u => u.IsActive && u.Role == "User")
                .Select(u => new UserResponse
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                FullName = u.FullName,
                Role = u.Role,
                IsActive = u.IsActive,
                NoTlp = u.NoTlp
            }).ToListAsync();
        }

        public async Task<UserResponse?> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return null;
            }

            return new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role,
                IsActive = user.IsActive,
                NoTlp = user.NoTlp
            };

        }

        public async Task<UserResponse> Create(CreateUserRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                throw new Exception("Username sudah ada");
            }

            var user = new User
            {
                Username = request.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Email = request.Email,
                FullName = request.FullName,
                Role = "User",
                NoTlp = request.NoTlp,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role,
                IsActive = user.IsActive,
                NoTlp = user.NoTlp
            };
        }

        public async Task<UserResponse?> Update(int id, UpdateUserRequest request)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null || !user.IsActive)
            {
                return null;
            }

            user.Username = request.Username;
            user.Email = request.Email;
            user.FullName = request.FullName;
            user.Role = request.Role;
            user.NoTlp = request.NoTlp;
            user.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(request.NewPassword))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            }

            await _context.SaveChangesAsync();

            return new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role,
                IsActive = user.IsActive,
                NoTlp = user.NoTlp
            };
        }

        public async Task<bool> Deactive(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null || !user.IsActive)
            {
                return false;
            }

            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
