using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace roleBasedAccessGoogle.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Username { get; set; } = null!;

        [MaxLength(255)]
        public string PasswordHash { get; set; } = null!;

        // ✅ New property to mark a user as Admin
        public bool IsAdmin { get; set; } = false;

        // Navigation property
        public virtual ICollection<UserDashboardPermission> UserDashboardPermissions { get; set; }
            = new List<UserDashboardPermission>();
    }
}
