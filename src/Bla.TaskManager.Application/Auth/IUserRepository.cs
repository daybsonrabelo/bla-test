using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.Application.Auth;

public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<UserAccount> AddAsync(UserAccount user, CancellationToken cancellationToken = default);
}