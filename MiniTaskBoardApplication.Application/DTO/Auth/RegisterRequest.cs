using System.ComponentModel.DataAnnotations;

namespace MiniTaskBoardApplication.Application.DTO.Auth
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(30, ErrorMessage = "Email cannot exceed 30 character.")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        public string Username { get; set; } = default!;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = default!;
    }
}