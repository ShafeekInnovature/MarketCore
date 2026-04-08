using MarketCore.Application.DTOs.Auth;

namespace MarketCore.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(RegisterDto request);
    Task<AuthResultDto> LoginAsync(LoginDto request);
    Task<AuthResultDto> RefreshTokenAsync(RefreshTokenDto request);
}
