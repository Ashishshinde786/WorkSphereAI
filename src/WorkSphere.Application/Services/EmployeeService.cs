
using System.Net.Mail;
using WorkSphere.Application.Common.Exceptions;
using WorkSphere.Application.Common.Interfaces;
using WorkSphere.Application.DTOs;
using WorkSphere.Domain.Entities;
using WorkSphere.Domain.Enums;

namespace WorkSphere.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<EmployeeDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var employees = await _employeeRepository
            .GetAllAsync(cancellationToken);

        return employees.Select(MapToDto).ToList();
    }

    public async Task<EmployeeDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var employee = await GetEmployeeOrThrowAsync(
            id, cancellationToken);

        return MapToDto(employee);
    }

    public async Task<EmployeeDto> CreateAsync(
        CreateEmployeeDto dto,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.EmployeeCode))
        {
            throw new BadRequestException(
                "Employee code is required.");
        }

        ValidateEmployee(
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.Designation,
            dto.DateOfBirth,
            dto.JoiningDate,
            dto.DepartmentId);

        var employeeCode = dto.EmployeeCode
            .Trim()
            .ToUpperInvariant();

        var email = dto.Email
            .Trim()
            .ToLowerInvariant();

        var employmentType =
            ParseEnum<EmploymentType>(dto.EmploymentType);

        var department = await GetDepartmentOrThrowAsync(
            dto.DepartmentId, cancellationToken);

        if (await _employeeRepository.ExistsByEmployeeCodeAsync(
                employeeCode,
                cancellationToken: cancellationToken))
        {
            throw new ConflictException(
                $"Employee code '{employeeCode}' already exists.");
        }

        await EnsureUniqueEmailAsync(
            email,
            null,
            cancellationToken);

        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            EmployeeCode = employeeCode,
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = email,
            PhoneNumber = dto.PhoneNumber?.Trim(),
            DateOfBirth = dto.DateOfBirth,
            JoiningDate = dto.JoiningDate,
            Designation = dto.Designation.Trim(),
            EmploymentType = employmentType,
            DepartmentId = dto.DepartmentId,
            Status = EmployeeStatus.Active
        };

        await _employeeRepository.AddAsync(
            employee, cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        employee.Department = department;

        return MapToDto(employee);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateEmployeeDto dto,
        CancellationToken cancellationToken = default)
    {
        var employee = await GetEmployeeOrThrowAsync(
            id, cancellationToken);

        ValidateEmployee(
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.Designation,
            dto.DateOfBirth,
            dto.JoiningDate,
            dto.DepartmentId);

        var email = dto.Email
            .Trim()
            .ToLowerInvariant();

        var employmentType =
            ParseEnum<EmploymentType>(dto.EmploymentType);

        var status =
            ParseEnum<EmployeeStatus>(dto.Status);

        var department = await GetDepartmentOrThrowAsync(
            dto.DepartmentId, cancellationToken);

        await EnsureUniqueEmailAsync(
            email,
            id,
            cancellationToken);

        employee.FirstName = dto.FirstName.Trim();
        employee.LastName = dto.LastName.Trim();
        employee.Email = email;
        employee.PhoneNumber = dto.PhoneNumber?.Trim();
        employee.DateOfBirth = dto.DateOfBirth;
        employee.JoiningDate = dto.JoiningDate;
        employee.Designation = dto.Designation.Trim();
        employee.EmploymentType = employmentType;
        employee.DepartmentId = dto.DepartmentId;
        employee.Department = department;
        employee.Status = status;

        _employeeRepository.Update(employee);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var employee = await GetEmployeeOrThrowAsync(
            id, cancellationToken);

        _employeeRepository.Delete(employee);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    private async Task<Employee> GetEmployeeOrThrowAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository
            .GetByIdAsync(id, cancellationToken);

        return employee ?? throw new NotFoundException(
            $"Employee with ID '{id}' was not found.");
    }

    private async Task<Department> GetDepartmentOrThrowAsync(
        Guid departmentId,
        CancellationToken cancellationToken)
    {
        var department = await _departmentRepository
            .GetByIdAsync(departmentId, cancellationToken);

        return department ?? throw new NotFoundException(
            $"Department with ID '{departmentId}' was not found.");
    }

    private async Task EnsureUniqueEmailAsync(
        string email,
        Guid? excludeId,
        CancellationToken cancellationToken)
    {
        if (await _employeeRepository.ExistsByEmailAsync(
                email,
                excludeId,
                cancellationToken))
        {
            throw new ConflictException(
                $"Employee email '{email}' already exists.");
        }
    }

    private static void ValidateEmployee(
        string firstName,
        string lastName,
        string email,
        string designation,
        DateOnly? dateOfBirth,
        DateOnly joiningDate,
        Guid departmentId)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new BadRequestException(
                "First name is required.");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new BadRequestException(
                "Last name is required.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new BadRequestException(
                "Email is required.");
        }

        var normalizedEmail = email.Trim();

        if (!MailAddress.TryCreate(
                normalizedEmail, out var mailAddress)
            || !string.Equals(
                mailAddress.Address,
                normalizedEmail,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestException(
                "Invalid email address.");
        }

        if (string.IsNullOrWhiteSpace(designation))
        {
            throw new BadRequestException(
                "Designation is required.");
        }

        if (departmentId == Guid.Empty)
        {
            throw new BadRequestException(
                "Department ID is required.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (joiningDate == default)
        {
            throw new BadRequestException(
                "Joining date is required.");
        }

        if (dateOfBirth.HasValue)
        {
            if (dateOfBirth.Value == default ||
                dateOfBirth.Value >= today)
            {
                throw new BadRequestException(
                    "Date of birth must be a valid past date.");
            }

            if (joiningDate <= dateOfBirth.Value)
            {
                throw new BadRequestException(
                    "Joining date must be after date of birth.");
            }
        }
    }

    private static TEnum ParseEnum<TEnum>(string value)
        where TEnum : struct, Enum
    {
        var allowedValues = Enum.GetNames<TEnum>();

        if (string.IsNullOrWhiteSpace(value)
            || !allowedValues.Contains(
                value.Trim(),
                StringComparer.OrdinalIgnoreCase)
            || !Enum.TryParse<TEnum>(
                value.Trim(), true, out var result))
        {
            throw new BadRequestException(
                $"Invalid {typeof(TEnum).Name}: '{value}'. " +
                $"Allowed values: " +
                $"{string.Join(", ", allowedValues)}");
        }

        return result;
    }

    private static EmployeeDto MapToDto(Employee employee)
    {
        return new EmployeeDto
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            PhoneNumber = employee.PhoneNumber,
            DateOfBirth = employee.DateOfBirth,
            JoiningDate = employee.JoiningDate,
            Designation = employee.Designation,
            EmploymentType = employee.EmploymentType.ToString(),
            DepartmentId = employee.DepartmentId,
            DepartmentName = employee.Department?.Name
                ?? string.Empty,
            Status = employee.Status.ToString()
        };
    }
}
