using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWings.Domain
{
    public class User
    {
        [Key]  // Primary Key
        public Guid UserId { get; set; } // Unique identifier for the user

        [Required] // Required field for username
        [StringLength(100)] // Maximum length of 100 characters
        public string UserName { get; set; } // Username for the user

        [Required]
        [StringLength(100)]
        public string Email { get; set; } // Email address of the user

        [Required]
        [StringLength(100)]
        public string PasswordHash { get; set; } // Hashed password for security

        [Required]
        [StringLength(50)]
        public string Role { get; set; } // Role of the user

        [Required]
        public DateTime CreatedAt { get; set; } // Timestamp when the user was created

        [Required]
        public bool IsActive { get; set; } // Indicates if the user account is active

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>(); // Navigation property for bookings made by the user

        public ICollection<Payment> Payments { get; set; } = new List<Payment>(); // Navigation property for payments made by the user

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>(); // Navigation property for notifications related to the user
    }
}
