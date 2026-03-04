using MediatR;
using Microsoft.AspNetCore.Identity;
using MiniTaskBoardApplication.Application.Core.Auth.Commands;
using MiniTaskBoardApplication.Application.DTO.Auth;
using MiniTaskBoardApplication.Domain.IRespository.Auth;
using MiniTaskBoardApplication.Domain.Models.Auth;

namespace MiniTaskBoardApplication.Application.Core.Auth.CommandHandlers
{
    public class LoginHandler : IRequestHandler<LoginCommand, AuthResponse>
    {
        private readonly IAuthRepository _repository;
        private readonly ITokenService _tokenService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public LoginHandler( IAuthRepository repo, ITokenService tokenService, IPasswordHasher<User> passwordHasher)
        {
            _repository = repo;
            _tokenService = tokenService;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByUsernameOrEmailAsync(request.UsernameOrEmail);

            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid Username");
            }

            var passwordVerificationResult =  _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (passwordVerificationResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Invalid Password");
            }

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
