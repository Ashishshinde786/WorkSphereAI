namespace WorkSphere.Application.DTOs;

public class UpdateEmployeeDto
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public DateOnly JoiningDate { get; set; }

    public string Designation { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string EmploymentType { get; set; } = string.Empty;

    public Guid DepartmentId { get; set; }
}