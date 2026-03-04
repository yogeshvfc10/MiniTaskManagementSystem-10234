using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniTaskBoardApplication.Infrastructure.DbConnection;
using MiniTaskBoardApplication.Infrastructure.DependencyInjection;

namespace MiniTaskBoardApplication.Infrastructure
{
    public static class ServiceRegisteration
    {
        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // DB connection
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

           // services.AddSingleton<DapperContext>();

            // Service dependency
            services.AddServiceRegisteration();
        }
    }
}
