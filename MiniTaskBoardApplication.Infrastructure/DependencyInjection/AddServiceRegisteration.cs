using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MiniTaskBoardApplication.Domain.IRespository.Auth;
using MiniTaskBoardApplication.Domain.IRespository.Tasks;
using MiniTaskBoardApplication.Domain.Models.Auth;
using MiniTaskBoardApplication.Infrastructure.Repository.Auth;
using MiniTaskBoardApplication.Infrastructure.Repository.Tasks;

namespace MiniTaskBoardApplication.Infrastructure.DependencyInjection
{
    public static class ServiceDependencies
    {
        public static void AddServiceRegisteration(this IServiceCollection services)
        {
            //JWT
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            services.AddScoped<ITaskRepository, TaskRepository>();
        }
    }
}
