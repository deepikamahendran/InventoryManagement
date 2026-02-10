using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models
{
    // Represents Admin user table in database
    // Used for authentication (Login)
    public class AdminUser
    {
        // Primary Key (Auto-incremented by EF Core)
        public int AdminUserId { get; set; }

        // Admin username (Required field)
        [Required]
        public string Username { get; set; }

        // Admin password (Required field)
        [Required]
        public string Password { get; set; }
    }
}
