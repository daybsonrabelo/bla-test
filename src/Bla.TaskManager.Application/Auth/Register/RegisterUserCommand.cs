namespace Bla.TaskManager.Application.Auth.Register;

public sealed record RegisterUserCommand(
    string Name,
    string Email,
    string Password);