using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkSphere.Application.Common.Interfaces;
using WorkSphere.Infrastructure.Authentication;
using WorkSphere.Infrastructure.Identity;
using WorkSphere.Infrastructure.Persistence;
using WorkSphere.Infrastructure.Repositories;

namespace WorkSphere.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' not found.");

        // Register DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Register Data Protection services
        services.AddDataProtection();

        // Register ASP.NET Core Identity
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            // Password configuration
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;

            // User configuration
            options.User.RequireUniqueEmail = true;

            // Account lockout configuration
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan =
                TimeSpan.FromMinutes(15);
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();

        // Register and validate JWT settings
        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection("Jwt"))
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Issuer),
                "JWT issuer is required.")
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Audience),
                "JWT audience is required.")
            .Validate(
                settings => IsValidJwtKey(settings.Key),
                "JWT key must be a valid Base64-encoded key of at least 64 bytes.")
            .Validate(
                settings => settings.ExpiryMinutes > 0,
                "JWT expiry minutes must be greater than zero.")
            .ValidateOnStart();

        // Register authentication services
        services.AddScoped<JwtTokenService>();

        services.AddScoped<IAuthService, AuthService>();

        // Register repositories
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        // Register Unit of Work
        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        return services;
    }

    private static bool IsValidJwtKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return false;
        }

        try
        {
            var keyBytes = Convert.FromBase64String(key);

            try
            {
                return keyBytes.Length >= 64;
            }
            finally
            {
                System.Security.Cryptography.CryptographicOperations
                    .ZeroMemory(keyBytes);
            }
        }
        catch (FormatException)
        {
            return false;
        }
    }
}