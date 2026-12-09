using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AssetRiskTracker.Api.Data;
using AssetRiskTracker.Api.DTOs.Auth;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AssetRiskTracker.Tests;

public class AuthEndpointsTests
{
    private sealed class TestApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = $"AuthApiTests_{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=localhost;Database=TestDb;Trusted_Connection=True;");
            builder.UseSetting("Jwt:Key", "integration-test-jwt-signing-key-at-least-32-chars!");
            builder.UseSetting("Jwt:Issuer", "AssetRiskTracker.TestApi");
            builder.UseSetting("Jwt:Audience", "AssetRiskTracker.TestClient");
            builder.UseSetting("Jwt:ExpirationMinutes", "60");

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.RemoveAll<DbContextOptions>();
                services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();

                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase(_databaseName));
            });
        }
    }

    [Fact]
    public async Task Register_Login_And_GetMe_FlowSucceeds()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var registerPayload = new RegisterRequest
        {
            Name = "Taylor Chen",
            Email = "taylor.chen@example.com",
            Password = "StrongPassword123!"
        };

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", registerPayload);
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        var registered = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(registered);
        Assert.False(string.IsNullOrWhiteSpace(registered.Token));
        Assert.Equal("taylor.chen@example.com", registered.User.Email);
        Assert.Equal("Inspector", registered.User.Role);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "taylor.chen@example.com",
            Password = "StrongPassword123!"
        });
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var loggedIn = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(loggedIn);
        Assert.False(string.IsNullOrWhiteSpace(loggedIn.Token));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loggedIn.Token);
        var meResponse = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);

        var me = await meResponse.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(me);
        Assert.Equal(registered.User.Id, me.Id);
        Assert.Equal("Taylor Chen", me.Name);
        Assert.Equal("taylor.chen@example.com", me.Email);
        Assert.Equal("Inspector", me.Role);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsConflict()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var payload = new RegisterRequest
        {
            Name = "Morgan Lee",
            Email = "morgan@example.com",
            Password = "StrongPassword123!"
        };

        var first = await client.PostAsJsonAsync("/api/auth/register", payload);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await client.PostAsJsonAsync("/api/auth/register", payload);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Register_InvalidPayload_ReturnsBadRequest()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Name = "A",
            Email = "not-an-email",
            Password = "short"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Name = "Jordan Kim",
            Email = "jordan@example.com",
            Password = "StrongPassword123!"
        });

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "jordan@example.com",
            Password = "WrongPassword123!"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, loginResponse.StatusCode);
    }

    [Fact]
    public async Task GetMe_WithoutToken_OrWithInvalidToken_ReturnsUnauthorized()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var unauthenticated = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not.a.valid.jwt");
        var invalidToken = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, invalidToken.StatusCode);
    }
}
