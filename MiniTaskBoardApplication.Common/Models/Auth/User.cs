using MiniTaskBoardApplication.Domain.Models.Core;
using System.ComponentModel.DataAnnotations;

namespace MiniTaskBoardApplication.Domain.Models.Auth
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        public string Username { get; set; } = default!;

        [Required(ErrorMessage = "Password hash is required.")]
        public string PasswordHash { get; set; } = default!;

        public bool IsActive { get; set; } = true;

        public string Role { get; set; } = "User";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

        public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
    }
}
