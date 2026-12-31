using WorkSphere.Domain.Common;
using WorkSphere.Domain.Enums;

namespace WorkSphere.Domain.Entities;

public class Employee : BaseEntity
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public DateOnly JoiningDate { get; set; }

    public string Designation { get; set; } = string.Empty;

    public EmployeeStatus Status { get; set; }
        = EmployeeStatus.Active;

    public EmploymentType EmploymentType { get; set; }

    public Guid DepartmentId { get; set; }

    public Department Department { get; set; } = null!;
}