using AssetRiskTracker.Api.DTOs.Auth;

namespace AssetRiskTracker.Api.Services;

public enum AuthFailureReason
{
    None = 0,
    Conflict = 1,
    Unauthorized = 2,
    NotFound = 3
}

/// <summary>
/// Represents the outcome of an authentication operation without relying on exceptions for flow control.
/// </summary>
public sealed record AuthResult<T>(
    bool IsSuccess,
    T? Data = default,
    AuthFailureReason FailureReason = AuthFailureReason.None,
    string? ErrorMessage = null)
{
    public static AuthResult<T> Success(T data) => new(true, data);

    public static AuthResult<T> Conflict(string message) =>
        new(false, default, AuthFailureReason.Conflict, message);

    public static AuthResult<T> Unauthorized(string message) =>
        new(false, default, AuthFailureReason.Unauthorized, message);

    public static AuthResult<T> NotFound(string message) =>
        new(false, default, AuthFailureReason.NotFound, message);
}

/// <summary>
/// Handles user registration, credential verification, and profile lookup.
/// </summary>
public interface IAuthService
{
    Task<AuthResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<AuthResult<UserDto>> GetCurrentUserAsync(int userId, CancellationToken cancellationToken = default);
}
