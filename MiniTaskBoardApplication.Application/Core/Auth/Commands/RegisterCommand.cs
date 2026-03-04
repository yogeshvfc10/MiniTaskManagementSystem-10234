using MediatR;
using MiniTaskBoardApplication.Application.DTO.Auth;

namespace MiniTaskBoardApplication.Application.Core.Auth.Commands
{
    public class RegisterCommand : IRequest<AuthResponse>                           // Request Object
    {
        public string Username { get; }                                             // Properties
        public string Email { get; }                                                // Properties
        public string Password { get; }                                             // Properties

        public RegisterCommand(string username, string email, string password)      // Constructor, Its job is to initialize (set) values of the class properties
        {
            Username = username;
            Email = email;
            Password = password;
        }
    }
}
