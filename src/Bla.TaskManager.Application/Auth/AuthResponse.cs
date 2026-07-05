namespace Bla.TaskManager.Application.Auth;

public sealed record AuthResponse(
    Guid UserId,
    string Name,
    string Email,
    string Token);