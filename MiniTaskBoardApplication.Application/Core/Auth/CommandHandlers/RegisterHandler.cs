using MediatR;
using Microsoft.AspNetCore.Identity;
using MiniTaskBoardApplication.Application.Core.Auth.Commands;
using MiniTaskBoardApplication.Application.DTO.Auth;
using MiniTaskBoardApplication.Domain.IRespository.Auth;
using MiniTaskBoardApplication.Domain.Models.Auth;

namespace MiniTaskBoardApplication.Application.Core.Auth.CommandHandlers
{
    public class RegisterHandler : IRequestHandler<RegisterCommand, AuthResponse>
    {
        private readonly IAuthRepository _repository;
        private readonly ITokenService _tokenService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public RegisterHandler( IAuthRepository repo, ITokenService tokenService, IPasswordHasher<User> passwordHasher)
        {
            _repository = repo;
            _tokenService = tokenService;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            // Check username exists
            var usernameExists = await _repository.GetByUsernameOrEmailAsync(request.Username);
            if (usernameExists != null)
            {
                throw new Exception("Username already exists");
            }

            // Check email exists
            var emailExists = await _repository.GetByUsernameOrEmailAsync(request.Email);
            if (emailExists != null)
            {
                throw new Exception("Email already exists");
            }

            // Create user
            var user = new User
            {
                Email = request.Email,
                Username = request.Username,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            await _repository.CreateUserAsync(user);

            // Generate tokens
            var accessToken = _tokenService.GenerateAccessToken(user);
            var (refreshToken, refreshExpiresAt) = _tokenService.GenerateRefreshToken();

            var token = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = refreshExpiresAt.UtcDateTime
            };

            await _repository.CreateRefreshTokenAsync(token);

            // Return AuthResponse directly
            return new AuthResponse
            {
                AccessToken = accessToken,
                AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(180),
                RefreshToken = refreshToken,
                RefreshTokenExpiresAt = refreshExpiresAt.UtcDateTime
            };
        }
    }
}