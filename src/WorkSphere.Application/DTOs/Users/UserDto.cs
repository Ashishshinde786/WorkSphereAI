
namespace WorkSphere.Application.DTOs.Users;

public sealed class UserDto
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public Guid? EmployeeId { get; set; }

    public IReadOnlyList<string> Roles { get; set; }
        = Array.Empty<string>();

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}
