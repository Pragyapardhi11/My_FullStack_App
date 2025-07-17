using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SmartWings.Application.DTO
{
    // DTO used during user registration
    public class UserRegisterDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "User" or "Admin"
    }

    // DTO used for login
    public class UserLoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    // DTO used to display user data after login or registration
    public class UserReadDto
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }

    // DTO used to reset password
    public class ResetPasswordDto
    {
        public string Email { get; set; }
        public string NewPassword { get; set; }
    }

    // DTO used to check if a user exists by email
    public class UserExistsDto
    {
        public string Email { get; set; }
    }
}