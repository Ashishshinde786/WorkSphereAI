
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkSphere.Application.Common.Constants;
using WorkSphere.Application.Common.Interfaces;
using WorkSphere.Application.DTOs;

namespace WorkSphere.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(
        IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    // GET: api/departments
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DepartmentDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var departments = await _departmentService
            .GetAllAsync(cancellationToken);

        return Ok(departments);
    }

    // GET: api/departments/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DepartmentDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var department = await _departmentService
            .GetByIdAsync(id, cancellationToken);

        if (department is null)
            return NotFound();

        return Ok(department);
    }

    // POST: api/departments
    [HttpPost]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<DepartmentDto>> Create(
        CreateDepartmentDto dto,
        CancellationToken cancellationToken)
    {
        var department = await _departmentService
            .CreateAsync(dto, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = department.Id },
            department);
    }

    // PUT: api/departments/{id}
    [HttpPut("{id:guid}")]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateDepartmentDto dto,
        CancellationToken cancellationToken)
    {
        var updated = await _departmentService
            .UpdateAsync(id, dto, cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/departments/{id}
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _departmentService
            .DeleteAsync(id, cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
