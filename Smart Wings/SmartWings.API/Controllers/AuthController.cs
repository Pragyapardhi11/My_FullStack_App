using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using System.Threading.Tasks;

namespace SmartWings.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // Register a new user
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            var exists = await _authService.UserExistsAsync(new UserExistsDto { Email = dto.Email });
            if (exists)
                return BadRequest("Email already exists.");

            var user = await _authService.RegisterAsync(dto);
            return Ok(user);
        }

        // login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            var user = await _authService.LoginAsync(dto);
            if (user == null)
                return Unauthorized("Invalid credentials.");

            return Ok(user);
        }

        // logout
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return Ok("Logged out successfully.");
        }

        // reset password
        [HttpPut("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);
            return result ? Ok("Password reset successfully.") : NotFound("User not found.");
        }

        // checks user exist or not
        [HttpPost("exists")]
        public async Task<IActionResult> UserExists([FromBody] UserExistsDto dto)
        {
            var exists = await _authService.UserExistsAsync(dto);
            return Ok(new { Exists = exists });
        }
    }
}