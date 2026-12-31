
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using WorkSphere.Application.Common.Constants;

namespace WorkSphere.Infrastructure.Identity;

public static class IdentityTestUserSeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("TestUserSeed:Enabled"))
        {
            return;
        }

        var testUsers = new[]
        {
            (
                Email: "hr.test@worksphereai.com",
                Role: RoleConstants.HR,
                PasswordKey: "TestUserSeed:HRPassword"
            ),
            (
                Email: "manager.test@worksphereai.com",
                Role: RoleConstants.Manager,
                PasswordKey: "TestUserSeed:ManagerPassword"
            ),
            (
                Email: "employee.test@worksphereai.com",
                Role: RoleConstants.Employee,
                PasswordKey: "TestUserSeed:EmployeePassword"
            )
        };

        foreach (var testUser in testUsers)
        {
            var password = configuration[testUser.PasswordKey];

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    $"Test user password is missing for " +
                    $"'{testUser.Email}'.");
            }

            await SeedUserAsync(
                userManager,
                testUser.Email,
                password,
                testUser.Role);
        }
    }

    private static async Task SeedUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string role)
    {
        var existingUser =
            await userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            var existingRoles =
                await userManager.GetRolesAsync(existingUser);

            if (existingRoles.Count != 1 ||
                !existingRoles.Contains(role) ||
                !existingUser.IsActive ||
                existingUser.EmployeeId is not null)
            {
                throw new InvalidOperationException(
                    $"Existing test user '{email}' does not " +
                    "match the expected account configuration.");
            }

            return;
        }

        var user = new ApplicationUser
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
            user,
            password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                ", ",
                createResult.Errors.Select(error =>
                    $"{error.Code}: {error.Description}"));

            throw new InvalidOperationException(
                $"Failed to create test user '{email}'. " +
                $"Errors: {errors}");
        }

        var roleResult = await userManager.AddToRoleAsync(
            user,
            role);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                ", ",
                roleResult.Errors.Select(error =>
                    $"{error.Code}: {error.Description}"));

            var cleanupResult =
                await userManager.DeleteAsync(user);

            if (!cleanupResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Role assignment and account cleanup " +
                    $"failed for '{email}'. " +
                    "Manual intervention is required.");
            }

            throw new InvalidOperationException(
                $"Failed to assign role '{role}' " +
                $"to '{email}'. Errors: {errors}");
        }
    }
}
