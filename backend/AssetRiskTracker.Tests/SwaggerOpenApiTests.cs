using System.Net;
using System.Text.Json;
using AssetRiskTracker.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AssetRiskTracker.Tests;

public class SwaggerOpenApiTests
{
    private sealed class EnvironmentApiFactory(string environmentName) : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = $"SwaggerTests_{Guid.NewGuid()}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(environmentName);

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
    public async Task Development_ServesSwaggerUiAndOpenApiWithJwtBearerSecurity()
    {
        await using var factory = new EnvironmentApiFactory("Development");
        using var client = factory.CreateClient();

        var swaggerResponse = await client.GetAsync("/swagger");
        Assert.Equal(HttpStatusCode.OK, swaggerResponse.StatusCode);

        var swaggerHtml = await swaggerResponse.Content.ReadAsStringAsync();
        Assert.Contains("Swagger UI", swaggerHtml);

        var indexJsResponse = await client.GetAsync("/swagger/index.js");
        Assert.Equal(HttpStatusCode.OK, indexJsResponse.StatusCode);

        var indexJs = await indexJsResponse.Content.ReadAsStringAsync();
        Assert.Contains("/openapi/v1.json", indexJs);

        var openApiResponse = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, openApiResponse.StatusCode);

        var openApiJson = await openApiResponse.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(openApiJson);
        var root = doc.RootElement;

        var bearerScheme = root
            .GetProperty("components")
            .GetProperty("securitySchemes")
            .GetProperty("Bearer");

        Assert.Equal("http", bearerScheme.GetProperty("type").GetString());
        Assert.Equal("bearer", bearerScheme.GetProperty("scheme").GetString());
        Assert.Equal("JWT", bearerScheme.GetProperty("bearerFormat").GetString());

        var paths = root.GetProperty("paths");
        var meOperation = paths.GetProperty("/api/auth/me").GetProperty("get");
        Assert.True(meOperation.TryGetProperty("security", out var meSecurity));
        Assert.Contains(meSecurity.EnumerateArray(), req => req.TryGetProperty("Bearer", out _));

        var loginOperation = paths.GetProperty("/api/auth/login").GetProperty("post");
        Assert.False(loginOperation.TryGetProperty("security", out _));

        var registerOperation = paths.GetProperty("/api/auth/register").GetProperty("post");
        Assert.False(registerOperation.TryGetProperty("security", out _));
    }

    [Fact]
    public async Task Production_DoesNotExposeSwaggerUiOrOpenApi()
    {
        await using var factory = new EnvironmentApiFactory("Production");
        using var client = factory.CreateClient();

        var swaggerResponse = await client.GetAsync("/swagger/index.html");
        Assert.Equal(HttpStatusCode.NotFound, swaggerResponse.StatusCode);

        var openApiResponse = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.NotFound, openApiResponse.StatusCode);
    }
}
