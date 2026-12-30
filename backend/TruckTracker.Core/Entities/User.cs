using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.Entities
{
    public class User
    {
        public int Id { get; set; }

        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;

        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? PasswordResetTokenHash { get; set; }
        public DateTime? PasswordResetTokenExpiresAt { get; set; }
        public string? PhotoUrl { get; set; }

        public string? LicenceNumber { get; set; }
        public DateOnly? LicenceExpiry { get; set; }

        public bool IsActive { get; set; } = true;
        public bool MustChangePassword { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
