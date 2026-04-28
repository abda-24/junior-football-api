using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Application.Mappings;
using JuniorFootball.Application.Services;
using JuniorFootball.Domain.Entities;
using JuniorFootball.Infrastructure.Authentication;
using JuniorFootball.Infrastructure.Persistence.Context;
using JuniorFootball.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Cms;
using System.Text;

namespace JuniorFootball.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["JwtSettings:Issuer"],
                ValidAudience = configuration["JwtSettings:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"]!))
            };
        });

        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<IWeeklyPlanService, WeeklyPlanService>();
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<TrainingMappingProfile>();
        });
        services.AddScoped<ITrainingService, TrainingService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IAiReportService, AiReportService>();
        services.AddScoped<IInjuryService, InjuryService>();
        services.AddScoped<ISkillTwinService, SkillTwinService>();
        return services;
    }
}