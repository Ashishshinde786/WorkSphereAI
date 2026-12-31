using Microsoft.AspNetCore.Identity;
using WorkSphere.Application.Common.Constants;

namespace WorkSphere.Infrastructure.Identity;

public static class IdentityRoleSeeder
{
    public static async Task SeedAsync(
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var roleName in RoleConstants.All)
        {
            var roleExists =
                await roleManager.RoleExistsAsync(roleName);

            if (roleExists)
            {
                continue;
            }

            var role = new IdentityRole<Guid>
            {
                Id = Guid.NewGuid(),
                Name = roleName
            };

            var result = await roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(error =>
                        $"{error.Code}: {error.Description}"));

                throw new InvalidOperationException(
                    $"Failed to create role '{roleName}'. " +
                    $"Errors: {errors}");
            }
        }
    }
}