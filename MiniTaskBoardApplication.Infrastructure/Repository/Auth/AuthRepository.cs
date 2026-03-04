using Microsoft.EntityFrameworkCore;
using MiniTaskBoardApplication.Domain.IRespository.Auth;
using MiniTaskBoardApplication.Domain.Models.Auth;
using MiniTaskBoardApplication.Infrastructure.DbConnection;

namespace MiniTaskBoardApplication.Infrastructure.Repository.Auth
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ApplicationDbContext _dbContext;                                 

        public AuthRepository(ApplicationDbContext db)                                    
        {
            _dbContext = db;
        }

        public async Task CreateUserAsync(User user)                                     
        {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail)        
        {
            return await _dbContext.Users                                                 
                            .Include(u => u.RefreshTokens)                             
                            .FirstOrDefaultAsync(u => u.Username == usernameOrEmail || u.Email == usernameOrEmail);
        }

        public async Task<User?> GetByIdAsync(int id)                                     
        {
            return await _dbContext.Users                                                   
                            .Include(u => u.RefreshTokens)                                
                            .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task CreateRefreshTokenAsync(RefreshToken refreshToken)              
        {
            await _dbContext.RefreshTokens.AddAsync(refreshToken);                       
            await _dbContext.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)              
        {
            return await _dbContext.RefreshTokens                                        
                    .Include(u => u.User)                                                  
                    .FirstOrDefaultAsync(rt => rt.Token == token);
        }

        public async Task RemoveRefreshTokenAsync(RefreshToken refreshToken)            
        {
            _dbContext.RefreshTokens.Remove(refreshToken);                               
            await _dbContext.SaveChangesAsync();
            await Task.CompletedTask;
        }
    }
}
