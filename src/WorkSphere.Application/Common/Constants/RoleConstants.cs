namespace WorkSphere.Application.Common.Constants;

public static class RoleConstants
{
    public const string Admin = "Admin";

    public const string HR = "HR";

    public const string Manager = "Manager";

    public const string Employee = "Employee";

    public static IReadOnlyList<string> All { get; } =
        Array.AsReadOnly(new[]
        {
            Admin,
            HR,
            Manager,
            Employee
        });
}