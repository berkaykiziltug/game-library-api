using GameLibrary.Application.Interfaces;
using GameLibrary.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GameLibrary.Application.Settings;
using FluentValidation;
using GameLibrary.Application.Validators;

namespace GameLibrary.Application.ExtensionMethods
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<JwtSettings>(
                configuration.GetSection("JwtSettings"));

            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IPlatformService, PlatformService>();
            services.AddScoped<IGameService, GameService>();
            services.AddScoped<IUserGameService, UserGameService>();

            //Fluent Validation
            services.AddValidatorsFromAssemblyContaining<RegisterValidator>();

            return services;
        }
    }
}