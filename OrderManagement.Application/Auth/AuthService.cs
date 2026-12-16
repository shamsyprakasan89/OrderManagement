using FluentValidation;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Abstractions;

namespace OrderManagement.Application.Auth;

public interface IAuthService
{
    /// <summary>Returns a token, or null when the credentials are wrong.</summary>
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}

public sealed class AuthService(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IValidator<LoginRequest> validator,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var user = await users.GetByUsernameAsync(request.Username, cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            logger.LogWarning("Failed login attempt for {Username}", request.Username);
            return null;
        }

        var (token, expires) = tokenService.CreateToken(user);
        logger.LogInformation("User {Username} logged in", user.Username);
        return new LoginResponse(token, "Bearer", expires, user.Username, user.Role);
    }
}
