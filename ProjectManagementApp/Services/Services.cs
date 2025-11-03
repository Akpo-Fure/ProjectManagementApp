using System.Runtime.CompilerServices;
using ProjectManagementApp.Interfaces;
using ProjectManagementApp.Services;

namespace ProjectManagementApp.Services
{
    public static class ServiceRegistration
    {
        public static void AddApplicationServices (this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IPasswordService, PasswordService>();
        }

    }
}
