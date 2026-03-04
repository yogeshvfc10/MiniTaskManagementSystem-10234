using System.ComponentModel.DataAnnotations;

namespace MiniTaskBoardApplication.Application.DTO.Auth
{
    public class RefreshRequest
    {
        [Required]
        public string RefreshToken { get; set; } = default!;
    }
}
