using RSMS.Application.Common.Models.Auth;

namespace RSMS.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<AuthResponse> LoginAsync(LoginRequest request, string? clientIp, CancellationToken ct);
    Task<AuthResponse> RegisterAsync(RegisterRequest request, string? clientIp, CancellationToken ct);
    Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, string? clientIp, CancellationToken ct);
    Task RevokeRefreshTokenAsync(RevokeTokenRequest request, string? clientIp, CancellationToken ct);
    Task<UserDto> GetCurrentUserAsync(string userId, CancellationToken ct);
    Task ChangePasswordAsync(string userId, ChangePasswordRequest request, CancellationToken ct);
}
