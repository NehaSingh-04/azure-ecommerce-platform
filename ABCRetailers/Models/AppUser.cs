using System;
using System.ComponentModel.DataAnnotations;

namespace ABCRetailers.Models
{
    public class AppUser
    {
        [Key]
        public Guid UserId { get; set; } = Guid.NewGuid();

        public string Username { get; set; }
        public string Password { get; set; }

        // "Admin" or "Customer"
        public string Role { get; set; } = "Customer";
    }
}
