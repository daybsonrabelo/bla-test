using Bla.TaskManager.Application.Auth;
using Bla.TaskManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bla.TaskManager.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly TaskManagerDbContext dbContext;

    public UserRepository(TaskManagerDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return dbContext.Users.AnyAsync(user => user.Email == email, cancellationToken);
    }

    public Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return dbContext.Users.SingleOrDefaultAsync(user => user.Email == email, cancellationToken);
    }

    public async Task<UserAccount> AddAsync(UserAccount user, CancellationToken cancellationToken = default)
    {
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
        return user;
    }
}