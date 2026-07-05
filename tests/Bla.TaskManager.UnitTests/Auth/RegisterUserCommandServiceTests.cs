using Bla.TaskManager.Application.Auth.Register;

namespace Bla.TaskManager.UnitTests.Auth;

public sealed class RegisterUserCommandServiceTests
{
    [Fact]
    public async Task RegisterAsync_ReturnsAuthResponse_WhenUserIsValid()
    {
        var service = new RegisterUserCommandService(
            new FakeUserRepository(),
            new FakePasswordHasher(),
            new FakeTokenProvider());

        var result = await service.RegisterAsync(new RegisterUserCommand(
            "Alice",
            "alice@example.com",
            "Password123"));

        Assert.Equal("Alice", result.Name);
        Assert.Equal("alice@example.com", result.Email);
        Assert.Equal("token-for-alice@example.com", result.Token);
    }

    [Fact]
    public async Task RegisterAsync_ThrowsInvalidOperationException_WhenEmailAlreadyExists()
    {
        var service = new RegisterUserCommandService(
            new FakeUserRepository([
                new() { Id = Guid.NewGuid(), Name = "Alice", Email = "alice@example.com", PasswordHash = "hashed::Password123" }
            ]),
            new FakePasswordHasher(),
            new FakeTokenProvider());

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegisterAsync(new RegisterUserCommand(
            "Alice",
            "alice@example.com",
            "Password123")));
    }
}