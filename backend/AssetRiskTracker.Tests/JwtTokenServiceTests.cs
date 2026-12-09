using System.IdentityModel.Tokens.Jwt;
using System.Text;
using AssetRiskTracker.Api.Configuration;
using AssetRiskTracker.Api.Models;
using AssetRiskTracker.Api.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AssetRiskTracker.Tests;

public class JwtTokenServiceTests
{
    private const string TestSigningKey = "test-only-jwt-signing-key-with-at-least-32-characters!";

    private static JwtOptions CreateOptions() => new()
    {
        Key = TestSigningKey,
        Issuer = "AssetRiskTracker.TestIssuer",
        Audience = "AssetRiskTracker.TestAudience",
        ExpirationMinutes = 45
    };

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    [Fact]
    public void GenerateToken_IncludesExpectedClaimsAndExpiration()
    {
        var fixedNow = new DateTimeOffset(2026, 12, 9, 15, 0, 0, TimeSpan.Zero);
        var options = CreateOptions();
        var service = new JwtTokenService(Options.Create(options), new FixedTimeProvider(fixedNow));

        var user = new User
        {
            Id = 42,
            Name = "Alex Rivera",
            Email = "alex.rivera@example.com",
            Role = UserRole.Admin
        };

        var result = service.GenerateToken(user);

        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal(fixedNow.UtcDateTime.AddMinutes(45), result.ExpiresAtUtc);

        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = options.Issuer,
            ValidateAudience = true,
            ValidAudience = options.Audience,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestSigningKey))
        };

        var principal = handler.ValidateToken(result.Token, validationParameters, out var validatedToken);
        var jwt = Assert.IsType<JwtSecurityToken>(validatedToken);

        Assert.Equal("42", principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value);
        Assert.Equal("alex.rivera@example.com", principal.FindFirst(JwtRegisteredClaimNames.Email)?.Value);
        Assert.Equal("Alex Rivera", principal.FindFirst(JwtRegisteredClaimNames.Name)?.Value);
        Assert.Equal("Admin", principal.FindFirst(JwtTokenService.RoleClaimType)?.Value);
        Assert.False(string.IsNullOrWhiteSpace(jwt.Id));
    }

    [Fact]
    public void GenerateToken_FailsValidationWithWrongSigningKey()
    {
        var fixedNow = new DateTimeOffset(2026, 12, 9, 15, 0, 0, TimeSpan.Zero);
        var options = CreateOptions();
        var service = new JwtTokenService(Options.Create(options), new FixedTimeProvider(fixedNow));

        var user = new User
        {
            Id = 7,
            Name = "Sam Patel",
            Email = "sam@example.com",
            Role = UserRole.Inspector
        };

        var result = service.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var wrongParams = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("different-signing-key-that-must-reject-the-token-1234"))
        };

        Assert.ThrowsAny<SecurityTokenException>(() =>
            handler.ValidateToken(result.Token, wrongParams, out _));
    }
}
