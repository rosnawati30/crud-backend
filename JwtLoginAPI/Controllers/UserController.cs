using JwtLoginAPI.Data;
using JwtLoginAPI.DTOs;
using JwtLoginAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtLoginAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _userService.GetAll();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = int.Parse(User.FindFirst("id")?.Value ?? "0");

            if(userId != id && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var result = await _userService.GetById(id);

            if (result == null)
            {
                return NotFound(new { message = "User tidak ditemukan" });
            }

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateUserRequest request)
        {
            try
            {
                var result = await _userService.Create(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new {message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, UpdateUserRequest request)
        {
            var result = await _userService.Update(id, request);

            if(result == null)
            {
                return NotFound(new {message = "User tidak ditemukan"});
            }

            return Ok(result);
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deactive(int id)
        {
            var result = await _userService.Deactive(id);

            if (!result)
            {
                return NotFound(new { message = "User tidak ditemukan atau tidak aktif" });
            }

            return Ok(new {message = "User berhasil dinonaktifkan"});
        }
    }
}
