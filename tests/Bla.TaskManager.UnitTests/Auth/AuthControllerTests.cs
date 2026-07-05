using System.Security.Claims;
using Bla.TaskManager.Api.Controllers;
using Bla.TaskManager.Application.Auth;
using Bla.TaskManager.Application.Auth.Login;
using Bla.TaskManager.Application.Auth.Register;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bla.TaskManager.UnitTests.Auth;

public sealed class AuthControllerTests
{
    [Fact]
    public async Task Register_ReturnsCreated_WhenCommandIsValid()
    {
        var controller = CreateController();

        var actionResult = await controller.Register(new RegisterUserCommand("Alice", "alice@example.com", "Password123"), CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var payload = Assert.IsType<AuthResponse>(createdResult.Value);
        Assert.Equal("alice@example.com", payload.Email);
    }

    [Fact]
    public async Task Login_ReturnsOk_WhenCredentialsAreValid()
    {
        var repository = new FakeUserRepository();
        var passwordHasher = new FakePasswordHasher();
        await repository.AddAsync(new Domain.Entities.UserAccount
        {
            Id = Guid.NewGuid(),
            Name = "Alice",
            Email = "alice@example.com",
            PasswordHash = passwordHasher.Hash("Password123")
        });
        var controller = CreateController(repository, passwordHasher);

        var actionResult = await controller.Login(new LoginCommand("alice@example.com", "Password123"), CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var payload = Assert.IsType<AuthResponse>(okResult.Value);
        Assert.Equal("alice@example.com", payload.Email);
    }

    [Fact]
    public void Public_ReturnsOk()
    {
        var controller = CreateController();

        var actionResult = controller.Public();

        Assert.IsType<OkObjectResult>(actionResult.Result);
    }

    [Fact]
    public void Me_ReturnsClaimValues()
    {
        var controller = CreateController();
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Name, "Alice"),
                    new Claim(ClaimTypes.Email, "alice@example.com")
                ],
                "TestAuth"))
            }
        };

        var actionResult = controller.Me();

        Assert.IsType<OkObjectResult>(actionResult.Result);
    }

    private static AuthController CreateController(FakeUserRepository? repository = null, FakePasswordHasher? passwordHasher = null)
    {
        repository ??= new FakeUserRepository();
        passwordHasher ??= new FakePasswordHasher();

        return new AuthController(
            new RegisterUserCommandService(repository, passwordHasher, new FakeTokenProvider()),
            new LoginCommandService(repository, passwordHasher, new FakeTokenProvider()));
    }
}