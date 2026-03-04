using Microsoft.EntityFrameworkCore;
using MiniTaskBoardApplication.Domain.IRespository.Auth;
using MiniTaskBoardApplication.Domain.Models.Auth;
using MiniTaskBoardApplication.Infrastructure.DbConnection;

namespace MiniTaskBoardApplication.Infrastructure.Repository.Auth
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ApplicationDbContext _dbContext;                                 // Dependency Injection

        public AuthRepository(ApplicationDbContext db)                                    // Database Context Injection in Constructor
        {
            _dbContext = db;
        }

        public async Task CreateUserAsync(User user)                                      // Create a User
        {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail)        // Get User by Username OR Email
        {
            return await _dbContext.Users                                                 // Finds a user by username OR email
                            .Include(u => u.RefreshTokens)                                // Loads related RefreshTokens using Include() Linq   
                            .FirstOrDefaultAsync(u => u.Username == usernameOrEmail || u.Email == usernameOrEmail);
        }

        public async Task<User?> GetByIdAsync(int id)                                     // Get User by ID
        {
            return await _dbContext.Users                                                 // Finds a user by Id   
                            .Include(u => u.RefreshTokens)                                // Loads related RefreshTokens using Include() Linq
                            .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task CreateRefreshTokenAsync(RefreshToken refreshToken)              // Create Refresh Token
        {
            await _dbContext.RefreshTokens.AddAsync(refreshToken);                        // Stores a refresh token in database using JWT Refresh token authentication
            await _dbContext.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)              // Get Refresh Token
        {
            return await _dbContext.RefreshTokens                                        // Finds a Refresh token by its value Used during token refresh  
                    .Include(u => u.User)                                                // Loads related User using Include() Linq  
                    .FirstOrDefaultAsync(rt => rt.Token == token);
        }

        public async Task RemoveRefreshTokenAsync(RefreshToken refreshToken)             // Remove Refresh Token
        {
            _dbContext.RefreshTokens.Remove(refreshToken);                               // Marks refresh token for deletion
            await _dbContext.SaveChangesAsync();
            await Task.CompletedTask;
        }
    }
}
