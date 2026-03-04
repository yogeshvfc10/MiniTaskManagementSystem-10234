using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniTaskBoardApplication.Application.Core.Auth.Commands;
using MiniTaskBoardApplication.Application.DTO.Auth;

namespace MiniTaskBoardApplication.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/auth")]                                                                  
    [ApiVersion("1.0")]                                                                                             
    [Tags("Auth")]
    [AllowAnonymous]                                                                                               
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;                                                                       

        public AuthController(IMediator mediator)                                                                   
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest dto)
        {
            var response = await _mediator.Send(new RegisterCommand(dto.Username, dto.Email, dto.Password));       
            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest dto)
        {
            var response = await _mediator.Send(new LoginCommand(dto.UsernameOrEmail, dto.Password));             
            return Ok(response);
        }
    }
}
