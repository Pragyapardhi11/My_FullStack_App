using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;

namespace SmartWings.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // Create user
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userService.CreateUserAsync(dto);
            return CreatedAtAction(nameof(GetUserById), new { userId = user.UserId }, user);
        }

        // Get all users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        // Get user by ID
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserById(Guid userId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            return user == null ? NotFound() : Ok(user);
        }

        // Update user
        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUser(Guid userId, [FromBody] UpdateUserDto dto)
        {
            if (userId != dto.UserId)
                return BadRequest("User ID mismatch.");

            var updatedUser = await _userService.UpdateUserAsync(dto);
            return updatedUser == null ? NotFound() : Ok(updatedUser);
        }

        // Delete user
        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUser(Guid userId)
        {
            var deleted = await _userService.DeleteUserAsync(userId);
            return deleted ? NoContent() : NotFound("User not found.");
        }
        
        [HttpPut("reactivate")]
        public async Task<IActionResult> ReactivateUser([FromBody] UserReactivateDto dto)
        {
            var success = await _userService.ReactivateUserAsync(dto);
            return success ? Ok("User reactivated successfully.") : NotFound("User not found.");
        }
    }
}