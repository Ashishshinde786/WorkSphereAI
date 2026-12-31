namespace WorkSphere.Application.DTOs.Authentication;

public sealed class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public DateTime ExpiresAt { get; set; }

    public Guid UserId { get; set; }

    public Guid? EmployeeId { get; set; }

    public string Email { get; set; } = string.Empty;

    public IReadOnlyList<string> Roles { get; set; }
        = Array.Empty<string>();
}