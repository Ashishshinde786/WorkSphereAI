using Microsoft.AspNetCore.Identity;
using WorkSphere.Application.Common.Exceptions;
using WorkSphere.Application.Common.Interfaces;
using WorkSphere.Application.DTOs.Authentication;
using WorkSphere.Infrastructure.Identity;

namespace WorkSphere.Infrastructure.Authentication;

public sealed class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly SignInManager<ApplicationUser> _signInManager;

    private readonly JwtTokenService _jwtTokenService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        JwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponseDto> LoginAsync(
        LoginRequestDto dto,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            throw new BadRequestException(
                "Email is required.");
        }

        if (string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new BadRequestException(
                "Password is required.");
        }

        var email = dto.Email.Trim();

        var user = await _userManager.FindByEmailAsync(email);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedException(
                "Invalid email or password.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        var signInResult =
            await _signInManager.CheckPasswordSignInAsync(
                user,
                dto.Password,
                lockoutOnFailure: true);

        if (!signInResult.Succeeded)
        {
            throw new UnauthorizedException(
                "Invalid email or password.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        var roles = await _userManager.GetRolesAsync(user);

        var (accessToken, expiresAt) =
            _jwtTokenService.GenerateToken(user, roles);

        return new LoginResponseDto
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresAt = expiresAt,
            UserId = user.Id,
            EmployeeId = user.EmployeeId,
            Email = user.Email ?? string.Empty,
            Roles = roles.ToArray()
        };
    }
}