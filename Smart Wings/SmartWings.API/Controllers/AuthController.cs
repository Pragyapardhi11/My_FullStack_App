using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthService authService, IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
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

        // 🔹 Login and generate JWT token
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginDto login)
        {
            if (login == null || string.IsNullOrEmpty(login.Email) || string.IsNullOrEmpty(login.Password))
                return BadRequest("Email and Password are required.");

            var user = await _authService.LoginAsync(login); // Expected to return UserReadDto

            if (user == null)
                return Unauthorized("Invalid credentials.");

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                Token = token,
                User = user
            });
        }

        // 🔹 Logout
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return Ok("Logged out successfully.");
        }

        // 🔹 Reset password
        [HttpPut("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);
            return result ? Ok("Password reset successfully.") : NotFound("User not found.");
        }

        // 🔹 Check if user exists
        [HttpPost("exists")]
        [AllowAnonymous]
        public async Task<IActionResult> UserExists([FromBody] UserExistsDto dto)
        {
            var exists = await _authService.UserExistsAsync(dto);
            return Ok(new { Exists = exists });
        }

        // 🔐 JWT Token Generator (API Layer)
        private string GenerateJwtToken(UserReadDto user)
        {
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);
            //header part
            // // Create a signing key using the symmetric security key
            var signingCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256
            );
            //payload part
            // Create claims for the user
            var claims = new[]
            {
                        new Claim(ClaimTypes.Name,user.UserName),
                        new Claim(ClaimTypes.Role, user.Role),
                    };
            // Set the expiration time for the token
            var expires = DateTime.UtcNow.AddMinutes(10);
            //signature part
            // Create the JWT token
            var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: expires,
        signingCredentials: signingCredentials
    );
            // Serialize the token to a string
            var tokenStr = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenStr;
        }
    }
}
