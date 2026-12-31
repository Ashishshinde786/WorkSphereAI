using WorkSphere.Application.DTOs.Authentication;

namespace WorkSphere.Application.Common.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(
        LoginRequestDto dto,
        CancellationToken cancellationToken = default);
}