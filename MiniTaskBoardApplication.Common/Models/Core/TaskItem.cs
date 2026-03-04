using MiniTaskBoardApplication.Domain.Models.Auth;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniTaskBoardApplication.Domain.Models.Core
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TicketNo { get; set; } = default!;

        [Required]
        public string WorkType { get; set; } = default!;

        [Required]
        public string Status { get; set; } = "Todo"; // Todo, InProgress, Done

        [Required]
        public string Description { get; set; } = default!;

        // Assign User (FK)
        [Required]
        [ForeignKey("User")]
        public int AssignedUserId { get; set; }

        [JsonIgnore]
        public User AssignedUser { get; set; } = default!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
