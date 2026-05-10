using Microsoft.AspNetCore.Mvc;
using JwtLoginAPI.Data;
using JwtLoginAPI.Services;
using JwtLoginAPI.DTOs;

namespace JwtLoginAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;

        public AuthController(AppDbContext context, IAuthService authService)
        {
            _context = context; 
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.Login(request);

            if (result == null)
            {
                return Unauthorized(new {message = "Username atau password salah" });
            }

            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var result = await _authService.Register(request);

            if (result == null)
            {
                return BadRequest(new { message = "Username sudah terdaftar" });
            }

            return Ok(result);
        }
    }
}
