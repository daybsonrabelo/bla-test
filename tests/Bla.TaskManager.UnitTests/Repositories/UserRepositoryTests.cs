using Bla.TaskManager.Domain.Entities;
using Bla.TaskManager.Infrastructure.Persistence;
using Bla.TaskManager.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bla.TaskManager.UnitTests.Repositories;

public sealed class UserRepositoryTests
{
    [Fact]
    public async Task ExistsByEmailAsync_ReturnsTrue_WhenUserExists()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Users.Add(new UserAccount
        {
            Id = Guid.NewGuid(),
            Name = "Alice",
            Email = "alice@example.com",
            PasswordHash = "hash"
        });
        await dbContext.SaveChangesAsync();

        var repository = new UserRepository(dbContext);

        var exists = await repository.ExistsByEmailAsync("alice@example.com");

        Assert.True(exists);
    }

    [Fact]
    public async Task ExistsByEmailAsync_ReturnsFalse_WhenUserDoesNotExist()
    {
        await using var dbContext = CreateDbContext();
        var repository = new UserRepository(dbContext);

        var exists = await repository.ExistsByEmailAsync("unknown@example.com");

        Assert.False(exists);
    }

    [Fact]
    public async Task GetByEmailAsync_ReturnsUser_WhenFound()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Users.Add(new UserAccount
        {
            Id = Guid.NewGuid(),
            Name = "Bob",
            Email = "bob@example.com",
            PasswordHash = "hash"
        });
        await dbContext.SaveChangesAsync();

        var repository = new UserRepository(dbContext);

        var user = await repository.GetByEmailAsync("bob@example.com");

        Assert.NotNull(user);
        Assert.Equal("Bob", user.Name);
    }

    [Fact]
    public async Task AddAsync_PersistsUser()
    {
        await using var dbContext = CreateDbContext();
        var repository = new UserRepository(dbContext);

        var created = await repository.AddAsync(new UserAccount
        {
            Id = Guid.NewGuid(),
            Name = "Carol",
            Email = "carol@example.com",
            PasswordHash = "hash"
        });

        Assert.Equal("carol@example.com", created.Email);
        Assert.True(await dbContext.Users.AnyAsync(user => user.Email == "carol@example.com"));
    }

    private static TaskManagerDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<TaskManagerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TaskManagerDbContext(options);
    }
}
