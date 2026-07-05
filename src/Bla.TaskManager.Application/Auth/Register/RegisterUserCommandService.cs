using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.Application.Auth.Register;

public sealed class RegisterUserCommandService
{
    private readonly IPasswordHasher passwordHasher;
    private readonly ITokenProvider tokenProvider;
    private readonly IUserRepository userRepository;

    public RegisterUserCommandService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenProvider tokenProvider)
    {
        this.userRepository = userRepository;
        this.passwordHasher = passwordHasher;
        this.tokenProvider = tokenProvider;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterUserCommand command, CancellationToken cancellationToken = default)
    {
        Validate(command);

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        var user = new UserAccount
        {
            Id = Guid.NewGuid(),
            Name = command.Name.Trim(),
            Email = normalizedEmail,
            PasswordHash = passwordHasher.Hash(command.Password)
        };

        var createdUser = await userRepository.AddAsync(user, cancellationToken);

        return new AuthResponse(
            createdUser.Id,
            createdUser.Name,
            createdUser.Email,
            tokenProvider.CreateToken(createdUser));
    }

    private static void Validate(RegisterUserCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
        {
            throw new ArgumentException("Name is required.", nameof(command));
        }

        if (string.IsNullOrWhiteSpace(command.Email))
        {
            throw new ArgumentException("Email is required.", nameof(command));
        }

        if (string.IsNullOrWhiteSpace(command.Password))
        {
            throw new ArgumentException("Password is required.", nameof(command));
        }
    }
}