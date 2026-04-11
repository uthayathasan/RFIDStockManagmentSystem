using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RSMS.Application.Common.Exceptions;
using RSMS.Application.Common.Interfaces;
using RSMS.Application.Common.Models.Auth;
using RSMS.Infrastructure.Persistence;
using RSMS.Infrastructure.Persistence.Identity;

namespace RSMS.Infrastructure.Identity.Services;

internal sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IJwtTokenService _tokenService;
    private readonly RSMSDbContext _dbContext;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IJwtTokenService tokenService,
        RSMSDbContext dbContext)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _dbContext = dbContext;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, string? clientIp, CancellationToken ct)
    {
        var user = await _userManager.FindByEmailAsync(request.Email)
            ?? throw new ForbiddenException("Invalid email or password.");

        if (!user.IsActive)
            throw new ForbiddenException("Account is deactivated.");

        if (await _userManager.IsLockedOutAsync(user))
            throw new ForbiddenException("Account is locked. Try again later.");

        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordValid)
        {
            await _userManager.AccessFailedAsync(user);
            throw new ForbiddenException("Invalid email or password.");
        }

        await _userManager.ResetAccessFailedCountAsync(user);
        user.RecordLogin();
        await _userManager.UpdateAsync(user);

        return await IssueTokensAsync(user, clientIp, ct);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, string? clientIp, CancellationToken ct)
    {
        var existing = await _userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
            throw new ConflictException($"A user with email '{request.Email}' already exists.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmployeeId = request.EmployeeId,
            WarehouseId = request.WarehouseId,
            Department = request.Department,
            EmailConfirmed = true,
            IsActive = true
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
            throw new BusinessRuleException(JoinIdentityErrors(createResult.Errors));

        var rolesToAssign = request.Roles is { Count: > 0 } ? request.Roles : new[] { "Operator" };
        foreach (var role in rolesToAssign)
        {
            if (await _roleManager.RoleExistsAsync(role))
                await _userManager.AddToRoleAsync(user, role);
        }

        return await IssueTokensAsync(user, clientIp, ct);
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, string? clientIp, CancellationToken ct)
    {
        var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken)
            ?? throw new ForbiddenException("Invalid access token.");

        var jwtId = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value
            ?? throw new ForbiddenException("Token is missing jti claim.");
        var userId = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
            ?? throw new ForbiddenException("Token is missing sub claim.");

        var stored = await _dbContext.RefreshTokens
            .SingleOrDefaultAsync(t => t.Token == request.RefreshToken, ct)
            ?? throw new ForbiddenException("Refresh token not found.");

        if (stored.UserId != userId)
            throw new ForbiddenException("Refresh token does not belong to this user.");
        if (stored.JwtId != jwtId)
            throw new ForbiddenException("Refresh token does not match access token.");
        if (!stored.IsActive)
            throw new ForbiddenException("Refresh token is no longer active.");

        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new ForbiddenException("User no longer exists.");
        if (!user.IsActive)
            throw new ForbiddenException("Account is deactivated.");

        // Rotate: revoke the old token, mint a new pair
        stored.RevokedAt = DateTime.UtcNow;
        stored.RevokedByIp = clientIp;
        stored.RevokedReason = "Replaced by new token";

        var response = await IssueTokensAsync(user, clientIp, ct);
        stored.ReplacedByToken = response.RefreshToken;
        await _dbContext.SaveChangesAsync(ct);

        return response;
    }

    public async Task RevokeRefreshTokenAsync(RevokeTokenRequest request, string? clientIp, CancellationToken ct)
    {
        var stored = await _dbContext.RefreshTokens
            .SingleOrDefaultAsync(t => t.Token == request.RefreshToken, ct)
            ?? throw new NotFoundException("RefreshToken", request.RefreshToken);

        if (!stored.IsActive)
            return;

        stored.RevokedAt = DateTime.UtcNow;
        stored.RevokedByIp = clientIp;
        stored.RevokedReason = "Revoked by user";
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<UserDto> GetCurrentUserAsync(string userId, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException("User", userId);

        var roles = await _userManager.GetRolesAsync(user);
        return ToDto(user, roles);
    }

    public async Task ChangePasswordAsync(string userId, ChangePasswordRequest request, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new NotFoundException("User", userId);

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
            throw new BusinessRuleException(JoinIdentityErrors(result.Errors));
    }

    private async Task<AuthResponse> IssueTokensAsync(ApplicationUser user, string? clientIp, CancellationToken ct)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var (accessToken, accessExpires, jwtId) = _tokenService.GenerateAccessToken(user.Id, user.Email!, roles);
        var (refreshToken, refreshExpires) = _tokenService.GenerateRefreshToken();

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            Token = refreshToken,
            JwtId = jwtId,
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = refreshExpires,
            CreatedByIp = clientIp
        });
        await _dbContext.SaveChangesAsync(ct);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = accessExpires,
            RefreshTokenExpiresAt = refreshExpires,
            User = ToDto(user, roles)
        };
    }

    private static UserDto ToDto(ApplicationUser user, IList<string> roles) => new()
    {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        FirstName = user.FirstName,
        LastName = user.LastName,
        FullName = user.FullName,
        EmployeeId = user.EmployeeId,
        WarehouseId = user.WarehouseId,
        Department = user.Department,
        IsActive = user.IsActive,
        LastLoginAt = user.LastLoginAt,
        Roles = roles.ToArray()
    };

    private static string JoinIdentityErrors(IEnumerable<IdentityError> errors) =>
        string.Join("; ", errors.Select(e => e.Description));
}
