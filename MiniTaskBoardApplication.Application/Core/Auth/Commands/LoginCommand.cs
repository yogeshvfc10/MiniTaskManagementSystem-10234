using MediatR;
using MiniTaskBoardApplication.Application.DTO.Auth;

namespace MiniTaskBoardApplication.Application.Core.Auth.Commands
{
    public class LoginCommand : IRequest<AuthResponse>                          // Request Object
    {
        public string UsernameOrEmail { get; set; }                             // Properties
        public string Password { get; set; }                                    // Properties

        public LoginCommand(string usernameOrEmail, string password)            // Constructor, Its job is to initialize (set) values of the class properties
        {
            UsernameOrEmail = usernameOrEmail;
            Password = password;
        }
    }
}
