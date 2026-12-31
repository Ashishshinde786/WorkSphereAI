
using Microsoft.Extensions.DependencyInjection;
using WorkSphere.Application.Common.Interfaces;
using WorkSphere.Application.Services;

namespace WorkSphere.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        // Register Application Services
        services.AddScoped<IDepartmentService, DepartmentService>();

        services.AddScoped<IEmployeeService, EmployeeService>();

        return services;
    }
}
