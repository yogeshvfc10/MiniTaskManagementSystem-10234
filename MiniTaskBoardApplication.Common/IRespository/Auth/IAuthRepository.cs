using MiniTaskBoardApplication.Domain.Models.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTaskBoardApplication.Domain.IRespository.Auth
{
    public interface IAuthRepository
    {
        Task CreateUserAsync(User user);
        Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail);
        Task<User?> GetByIdAsync(int id);
        Task CreateRefreshTokenAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task RemoveRefreshTokenAsync(RefreshToken refreshToken);
    }
}
