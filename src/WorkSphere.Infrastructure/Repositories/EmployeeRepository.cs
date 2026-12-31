
using Microsoft.EntityFrameworkCore;
using WorkSphere.Application.Common.Interfaces;
using WorkSphere.Domain.Entities;
using WorkSphere.Infrastructure.Persistence;

namespace WorkSphere.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Employee>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Where(e => !e.IsDeleted)
            .OrderBy(e => e.FirstName)
            .ThenBy(e => e.LastName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Employee?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(
                e => e.Id == id && !e.IsDeleted,
                cancellationToken);
    }

    public async Task<bool> ExistsByEmployeeCodeAsync(
        string employeeCode,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AnyAsync(
                e => e.EmployeeCode == employeeCode &&
                     (!excludeId.HasValue ||
                      e.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AnyAsync(
                e => e.Email == email &&
                     (!excludeId.HasValue ||
                      e.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task AddAsync(
        Employee employee,
        CancellationToken cancellationToken = default)
    {
        await _context.Employees.AddAsync(
            employee,
            cancellationToken);
    }

    public void Update(Employee employee)
    {
        employee.UpdatedAt = DateTime.UtcNow;

        _context.Employees.Update(employee);
    }

    public void Delete(Employee employee)
    {
        employee.IsDeleted = true;
        employee.UpdatedAt = DateTime.UtcNow;

        _context.Employees.Update(employee);
    }
}
