using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniTaskBoardApplication.Application.Core.Auth.Commands;
using MiniTaskBoardApplication.Application.DTO.Auth;

namespace MiniTaskBoardApplication.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/auth")]                                                                  // Base URL route with API versioning    
    [ApiVersion("1.0")]                                                                                             // Marks this as version 1.0 of the API
    [Tags("Auth")]
    [AllowAnonymous]                                                                                                // Allows requests without authentication by default
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;                                                                       // Dependency Injection

        public AuthController(IMediator mediator)                                                                   // Injected via Constructor
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest dto)
        {
            var response = await _mediator.Send(new RegisterCommand(dto.Username, dto.Email, dto.Password));        // Accepts a RegisterRequest containing user registration info
            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest dto)
        {
            var response = await _mediator.Send(new LoginCommand(dto.UsernameOrEmail, dto.Password));               // Accepts a LoginRequest Returns login result including JWT tokens
            return Ok(response);
        }
    }
}
