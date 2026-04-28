using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Application.Mappings;
using JuniorFootball.Application.Services;
using JuniorFootball.Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Service_Abstraction;

namespace JuniorFootball.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IUserProfileService, UserProfileService>();

        services.AddHttpClient<
            IAiIntegrationService,
            AiIntegrationService>();

        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<UserProfileMappingProfile>();
        }, AppDomain.CurrentDomain.GetAssemblies());

        services.Configure<
            Microsoft.AspNetCore.Http.Features.FormOptions>(
            options =>
            {
                options.MultipartBodyLengthLimit = 104857600;
            });

        services.Configure<IISServerOptions>(
            options =>
            {
                options.MaxRequestBodySize = 104857600;
            });

        return services;
    }
}