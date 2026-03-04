using MediatR;
using MiniTaskBoardApplication.Application.DTO.Auth;

namespace MiniTaskBoardApplication.Application.Core.Auth.Commands
{
    public class LoginCommand : IRequest<AuthResponse>                          
    {
        public string UsernameOrEmail { get; set; }                             
        public string Password { get; set; }                                   

        public LoginCommand(string usernameOrEmail, string password)           
        {
            UsernameOrEmail = usernameOrEmail;
            Password = password;
        }
    }
}
