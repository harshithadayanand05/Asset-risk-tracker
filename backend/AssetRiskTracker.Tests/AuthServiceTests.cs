using AssetRiskTracker.Api.Configuration;
using AssetRiskTracker.Api.Data;
using AssetRiskTracker.Api.DTOs.Auth;
using AssetRiskTracker.Api.Models;
using AssetRiskTracker.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AssetRiskTracker.Tests;

public class AuthServiceTests
{
    private static (AppDbContext Db, AuthService Service) CreateContextAndService()
    {
        var dbOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"AuthServiceTests_{Guid.NewGuid()}")
            .Options;

        var db = new AppDbContext(dbOptions);
        var jwtOptions = Options.Create(new JwtOptions
        {
            Key = "test-only-jwt-signing-key-with-at-least-32-characters!",
            Issuer = "AssetRiskTracker.Tests",
            Audience = "AssetRiskTracker.Tests",
            ExpirationMinutes = 60
        });

        var jwtService = new JwtTokenService(jwtOptions, TimeProvider.System);
        var passwordHasher = new PasswordHasher<User>();
        var authService = new AuthService(db, passwordHasher, jwtService);

        return (db, authService);
    }

    [Fact]
    public async Task RegisterAsync_CreatesHashedInspectorUserAndReturnsJwt()
    {
        var (db, service) = CreateContextAndService();
        await using var _ = db;

        var result = await service.RegisterAsync(new RegisterRequest
        {
            Name = "  Jane Doe  ",
            Email = "  Jane.Doe@Example.COM ",
            Password = "SecurePassword123!"
        });

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.False(string.IsNullOrWhiteSpace(result.Data.Token));
        Assert.Equal("Jane Doe", result.Data.User.Name);
        Assert.Equal("jane.doe@example.com", result.Data.User.Email);
        Assert.Equal(UserRole.Inspector.ToString(), result.Data.User.Role);

        var savedUser = await db.Users.SingleAsync();
        Assert.NotEqual("SecurePassword123!", savedUser.PasswordHash);
        Assert.Equal("jane.doe@example.com", savedUser.Email);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ReturnsConflict()
    {
        var (db, service) = CreateContextAndService();
        await using var _ = db;

        await service.RegisterAsync(new RegisterRequest
        {
            Name = "First User",
            Email = "duplicate@example.com",
            Password = "SecurePassword123!"
        });

        var duplicateResult = await service.RegisterAsync(new RegisterRequest
        {
            Name = "Second User",
            Email = "  DUPLICATE@example.com ",
            Password = "AnotherPassword123!"
        });

        Assert.False(duplicateResult.IsSuccess);
        Assert.Equal(AuthFailureReason.Conflict, duplicateResult.FailureReason);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        var (db, service) = CreateContextAndService();
        await using var _ = db;

        await service.RegisterAsync(new RegisterRequest
        {
            Name = "Inspector One",
            Email = "inspector@example.com",
            Password = "CorrectPassword123!"
        });

        var loginResult = await service.LoginAsync(new LoginRequest
        {
            Email = "INSPECTOR@example.com",
            Password = "CorrectPassword123!"
        });

        Assert.True(loginResult.IsSuccess);
        Assert.NotNull(loginResult.Data);
        Assert.False(string.IsNullOrWhiteSpace(loginResult.Data.Token));
        Assert.Equal("inspector@example.com", loginResult.Data.User.Email);
    }

    [Theory]
    [InlineData("unknown@example.com", "CorrectPassword123!")]
    [InlineData("inspector@example.com", "WrongPassword!")]
    public async Task LoginAsync_InvalidCredentials_ReturnsGenericUnauthorized(string email, string password)
    {
        var (db, service) = CreateContextAndService();
        await using var _ = db;

        await service.RegisterAsync(new RegisterRequest
        {
            Name = "Inspector One",
            Email = "inspector@example.com",
            Password = "CorrectPassword123!"
        });

        var result = await service.LoginAsync(new LoginRequest
        {
            Email = email,
            Password = password
        });

        Assert.False(result.IsSuccess);
        Assert.Equal(AuthFailureReason.Unauthorized, result.FailureReason);
        Assert.Equal("Invalid email or password.", result.ErrorMessage);
    }

    [Fact]
    public async Task GetCurrentUserAsync_MissingUser_ReturnsNotFound()
    {
        var (db, service) = CreateContextAndService();
        await using var _ = db;

        var result = await service.GetCurrentUserAsync(9999);

        Assert.False(result.IsSuccess);
        Assert.Equal(AuthFailureReason.NotFound, result.FailureReason);
    }
}
