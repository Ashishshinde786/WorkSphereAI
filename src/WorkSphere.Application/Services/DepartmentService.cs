
using WorkSphere.Application.Common.Exceptions;
using WorkSphere.Application.Common.Interfaces;
using WorkSphere.Application.DTOs;
using WorkSphere.Domain.Entities;

namespace WorkSphere.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DepartmentService(
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork)
    {
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<DepartmentDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var departments = await _departmentRepository
            .GetAllAsync(cancellationToken);

        return departments.Select(MapToDto).ToList();
    }

    public async Task<DepartmentDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var department = await _departmentRepository
            .GetByIdAsync(id, cancellationToken);

        if (department is null)
        {
            throw new NotFoundException(
                $"Department with ID '{id}' was not found.");
        }

        return MapToDto(department);
    }

    public async Task<DepartmentDto> CreateAsync(
        CreateDepartmentDto dto,
        CancellationToken cancellationToken = default)
    {
        ValidateDepartment(
            dto.Name,
            dto.Code,
            dto.Description);

        var name = dto.Name.Trim();
        var code = dto.Code.Trim().ToUpperInvariant();

        await EnsureUniqueDepartmentAsync(
            name,
            code,
            null,
            cancellationToken);

        var department = new Department
        {
            Id = Guid.NewGuid(),
            Name = name,
            Code = code,
            Description = dto.Description?.Trim()
        };

        await _departmentRepository.AddAsync(
            department,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return MapToDto(department);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateDepartmentDto dto,
        CancellationToken cancellationToken = default)
    {
        var department = await _departmentRepository
            .GetByIdAsync(id, cancellationToken);

        if (department is null)
        {
            throw new NotFoundException(
                $"Department with ID '{id}' was not found.");
        }

        ValidateDepartment(
            dto.Name,
            dto.Code,
            dto.Description);

        var name = dto.Name.Trim();
        var code = dto.Code.Trim().ToUpperInvariant();

        await EnsureUniqueDepartmentAsync(
            name,
            code,
            id,
            cancellationToken);

        department.Name = name;
        department.Code = code;
        department.Description = dto.Description?.Trim();

        _departmentRepository.Update(department);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var department = await _departmentRepository
            .GetByIdAsync(id, cancellationToken);

        if (department is null)
        {
            throw new NotFoundException(
                $"Department with ID '{id}' was not found.");
        }

        var hasEmployees = await _departmentRepository
            .HasEmployeesAsync(id, cancellationToken);

        if (hasEmployees)
        {
            throw new ConflictException(
                $"Department '{department.Name}' cannot be " +
                "deleted because employees are assigned to it. " +
                "Reassign or delete those employees first.");
        }

        _departmentRepository.Delete(department);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    private async Task EnsureUniqueDepartmentAsync(
        string name,
        string code,
        Guid? excludeId,
        CancellationToken cancellationToken)
    {
        var codeExists = await _departmentRepository
            .ExistsByCodeAsync(
                code,
                excludeId,
                cancellationToken);

        if (codeExists)
        {
            throw new ConflictException(
                $"Department code '{code}' already exists.");
        }

        var nameExists = await _departmentRepository
            .ExistsByNameAsync(
                name,
                excludeId,
                cancellationToken);

        if (nameExists)
        {
            throw new ConflictException(
                $"Department name '{name}' already exists.");
        }
    }

    private static void ValidateDepartment(
        string name,
        string code,
        string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BadRequestException(
                "Department name is required.");
        }

        if (name.Trim().Length > 100)
        {
            throw new BadRequestException(
                "Department name cannot exceed 100 characters.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new BadRequestException(
                "Department code is required.");
        }

        if (code.Trim().Length > 20)
        {
            throw new BadRequestException(
                "Department code cannot exceed 20 characters.");
        }

        if (description is not null &&
            description.Trim().Length > 500)
        {
            throw new BadRequestException(
                "Department description cannot exceed 500 characters.");
        }
    }

    private static DepartmentDto MapToDto(
        Department department)
    {
        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Code = department.Code,
            Description = department.Description
        };
    }
}
