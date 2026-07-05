using Bla.TaskManager.Application.Auth;
using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.UnitTests.Auth;

internal sealed class FakeUserRepository : IUserRepository
{
    private readonly List<UserAccount> users;

    public FakeUserRepository(IEnumerable<UserAccount>? seedUsers = null)
    {
        users = seedUsers?.ToList() ?? [];
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(users.Any(user => user.Email == email));
    }

    public Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(users.SingleOrDefault(user => user.Email == email));
    }

    public Task<UserAccount> AddAsync(UserAccount user, CancellationToken cancellationToken = default)
    {
        users.Add(user);
        return Task.FromResult(user);
    }
}