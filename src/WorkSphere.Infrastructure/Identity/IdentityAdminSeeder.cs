
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using WorkSphere.Application.Common.Constants;

namespace WorkSphere.Infrastructure.Identity;

public static class IdentityAdminSeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        var email = configuration["AdminSeed:Email"];
        var password = configuration["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Administrator seed credentials are missing.");
        }

        email = email.Trim();

        var existingUser =
            await userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            if (!await userManager.IsInRoleAsync(
                    existingUser, RoleConstants.Admin))
            {
                throw new InvalidOperationException(
                    "The configured administrator email belongs " +
                    "to an existing user without the Admin role.");
            }

            return;
        }

        var adminUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            EmployeeId = null,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await userManager.CreateAsync(
            adminUser,
            password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                ", ",
                createResult.Errors.Select(error =>
                    $"{error.Code}: {error.Description}"));

            throw new InvalidOperationException(
                $"Failed to create administrator. Errors: {errors}");
        }

        var roleResult = await userManager.AddToRoleAsync(
            adminUser,
            RoleConstants.Admin);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                ", ",
                roleResult.Errors.Select(error =>
                    $"{error.Code}: {error.Description}"));

            var cleanupResult =
                await userManager.DeleteAsync(adminUser);

            if (!cleanupResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Administrator role assignment and account " +
                    "cleanup failed. Manual intervention is required.");
            }

            throw new InvalidOperationException(
                $"Failed to assign Admin role. Errors: {errors}");
        }
    }
}
