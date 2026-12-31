
using Microsoft.EntityFrameworkCore;
using WorkSphere.Application.Common.Interfaces;
using WorkSphere.Domain.Entities;
using WorkSphere.Infrastructure.Persistence;

namespace WorkSphere.Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly ApplicationDbContext _context;

    public DepartmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Department>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .AsNoTracking()
            .Where(d => !d.IsDeleted)
            .OrderBy(d => d.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Department?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .FirstOrDefaultAsync(
                d => d.Id == id && !d.IsDeleted,
                cancellationToken);
    }

    public async Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .AnyAsync(
                d => d.Code == code &&
                     (!excludeId.HasValue ||
                      d.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        string name,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .AnyAsync(
                d => d.Name == name &&
                     (!excludeId.HasValue ||
                      d.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task<bool> HasEmployeesAsync(
        Guid departmentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AnyAsync(
                e => e.DepartmentId == departmentId &&
                     !e.IsDeleted,
                cancellationToken);
    }

    public async Task AddAsync(
        Department department,
        CancellationToken cancellationToken = default)
    {
        await _context.Departments.AddAsync(
            department,
            cancellationToken);
    }

    public void Update(Department department)
    {
        department.UpdatedAt = DateTime.UtcNow;

        _context.Departments.Update(department);
    }

    public void Delete(Department department)
    {
        department.IsDeleted = true;
        department.UpdatedAt = DateTime.UtcNow;

        _context.Departments.Update(department);
    }
}
