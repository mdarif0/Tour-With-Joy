using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace TourWithJoy.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Role { get; set; } // "Admin" or "User"

        // NEW — for Forgot Password
        public string ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
    }
}
