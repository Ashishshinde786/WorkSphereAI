namespace WorkSphere.Application.DTOs;

public class CreateEmployeeDto
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public DateOnly JoiningDate { get; set; }

    public string Designation { get; set; } = string.Empty;

    public string EmploymentType { get; set; } = string.Empty;

    public Guid DepartmentId { get; set; }
}