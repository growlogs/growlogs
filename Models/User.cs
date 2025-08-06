using System.ComponentModel.DataAnnotations;

namespace GrowlogsApp.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        public required string Email { get; set; }

        public required string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "User"; // "Admin", "Editor", etc.

        public bool IsBanned { get; set; } = false;

        public virtual ICollection<GrowSession> GrowSessions { get; set; } = new List<GrowSession>();

    }
}
