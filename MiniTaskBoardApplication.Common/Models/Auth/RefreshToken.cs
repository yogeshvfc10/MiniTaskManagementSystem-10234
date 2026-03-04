using System.ComponentModel.DataAnnotations;

namespace MiniTaskBoardApplication.Domain.Models.Auth
{
    public class RefreshToken
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Token { get; set; } = default!;

        [Required]
        public DateTime ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // FK
        [Required]
        public int UserId { get; set; }

        // Navigation
        public User User { get; set; } = default!;
    }
}
