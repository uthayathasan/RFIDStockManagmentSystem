using System.Security.Claims;

namespace RSMS.Application.Common.Interfaces;

public interface IJwtTokenService
{
    /// <summary>
    /// Generates a signed JWT access token. <paramref name="jwtId"/> receives the
    /// generated <c>jti</c> claim so callers can persist it on the matching refresh
    /// token for rotation chain validation.
    /// </summary>
    (string token, DateTime expiresAt, string jwtId) GenerateAccessToken(
        string userId,
        string email,
        IEnumerable<string> roles,
        IEnumerable<Claim>? extraClaims = null);

    /// <summary>
    /// Generates a cryptographically random opaque refresh token string and the
    /// UTC instant at which it expires.
    /// </summary>
    (string token, DateTime expiresAt) GenerateRefreshToken();

    /// <summary>
    /// Reads claims from a possibly expired access token without enforcing the
    /// expiry. Used by refresh-token flow to verify the matching jti and user.
    /// Returns null if the token is malformed or signed with the wrong key.
    /// </summary>
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
