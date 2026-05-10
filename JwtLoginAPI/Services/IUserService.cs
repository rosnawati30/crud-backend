using JwtLoginAPI.DTOs;

namespace JwtLoginAPI.Services
{
    public interface IUserService
    {
        Task<List<UserResponse>> GetAll();
        Task<UserResponse?> GetById(int id);
        Task<UserResponse> Create(CreateUserRequest request);
        Task<UserResponse?> Update(int id, UpdateUserRequest request);
        Task<bool> Deactive(int id);
    }
}
