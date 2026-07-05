using Bla.TaskManager.Application.Auth.Login;
using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.UnitTests.Auth;

public sealed class LoginCommandServiceTests
{
    [Fact]
    public async Task LoginAsync_ReturnsAuthResponse_WhenCredentialsAreValid()
    {
        var service = new LoginCommandService(
            new FakeUserRepository([
                new UserAccount { Id = Guid.NewGuid(), Name = "Bob", Email = "bob@example.com", PasswordHash = "hashed::Password123" }
            ]),
            new FakePasswordHasher(),
            new FakeTokenProvider());

        var result = await service.LoginAsync(new LoginCommand("bob@example.com", "Password123"));

        Assert.Equal("Bob", result.Name);
        Assert.Equal("token-for-bob@example.com", result.Token);
    }

    [Fact]
    public async Task LoginAsync_ThrowsUnauthorizedAccessException_WhenCredentialsAreInvalid()
    {
        var service = new LoginCommandService(
            new FakeUserRepository(),
            new FakePasswordHasher(),
            new FakeTokenProvider());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.LoginAsync(new LoginCommand("bob@example.com", "wrong")));
    }
}