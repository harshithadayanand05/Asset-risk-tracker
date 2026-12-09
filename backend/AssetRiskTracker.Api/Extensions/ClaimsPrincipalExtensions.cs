using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AssetRiskTracker.Api.Extensions;

/// <summary>
/// Convenience helpers for extracting authenticated user claims.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static int? GetUserId(this ClaimsPrincipal principal)
    {
        var rawId = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(rawId, out var userId) ? userId : null;
    }
}
