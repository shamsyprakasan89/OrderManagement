using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using OrderManagement.Application.Abstractions;
using OrderManagement.Application.Auth;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Security;

namespace OrderManagement.Tests.Application;

public class AuthServiceTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<ITokenService> _tokens = new();

    private AuthService CreateService() =>
        new(_users.Object, _hasher, _tokens.Object, new LoginRequestValidator(), NullLogger<AuthService>.Instance);

    [Fact]
    public async Task LoginAsync_CorrectPassword_ReturnsToken()
    {
        var user = new User { Id = 1, Username = "admin", PasswordHash = _hasher.Hash("Secret123!"), Role = Roles.Admin };
        _users.Setup(u => u.GetByUsernameAsync("admin", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _tokens.Setup(t => t.CreateToken(user)).Returns(("token-value", DateTime.UtcNow.AddHours(1)));

        var result = await CreateService().LoginAsync(new LoginRequest("admin", "Secret123!"));

        Assert.NotNull(result);
        Assert.Equal("token-value", result.AccessToken);
        Assert.Equal(Roles.Admin, result.Role);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ReturnsNull_AndIssuesNoToken()
    {
        var user = new User { Id = 1, Username = "admin", PasswordHash = _hasher.Hash("Secret123!") };
        _users.Setup(u => u.GetByUsernameAsync("admin", It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var result = await CreateService().LoginAsync(new LoginRequest("admin", "wrong"));

        Assert.Null(result);
        _tokens.Verify(t => t.CreateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void PasswordHasher_UsesRandomSalt_AndVerifies()
    {
        var first = _hasher.Hash("pw");
        var second = _hasher.Hash("pw");

        Assert.NotEqual(first, second);
        Assert.True(_hasher.Verify("pw", first));
        Assert.False(_hasher.Verify("other", first));
    }
}
