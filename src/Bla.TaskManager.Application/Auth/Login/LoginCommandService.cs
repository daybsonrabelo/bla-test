namespace Bla.TaskManager.Application.Auth.Login;

public sealed class LoginCommandService
{
    private readonly IPasswordHasher passwordHasher;
    private readonly ITokenProvider tokenProvider;
    private readonly IUserRepository userRepository;

    public LoginCommandService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenProvider tokenProvider)
    {
        this.userRepository = userRepository;
        this.passwordHasher = passwordHasher;
        this.tokenProvider = tokenProvider;
    }

    public async Task<AuthResponse> LoginAsync(LoginCommand command, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrWhiteSpace(command.Password))
        {
            throw new ArgumentException("Email and password are required.", nameof(command));
        }

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null || !passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        return new AuthResponse(
            user.Id,
            user.Name,
            user.Email,
            tokenProvider.CreateToken(user));
    }
}