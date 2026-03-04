using MediatR;
using MiniTaskBoardApplication.Application.DTO.Auth;

namespace MiniTaskBoardApplication.Application.Core.Auth.Commands
{
    public class RegisterCommand : IRequest<AuthResponse>                          
    {
        public string Username { get; }                                            
        public string Email { get; }                                                
        public string Password { get; }                                            

        public RegisterCommand(string username, string email, string password)      
        {
            Username = username;
            Email = email;
            Password = password;
        }
    }
}
