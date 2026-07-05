using Bla.TaskManager.Application.Auth;
using Bla.TaskManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bla.TaskManager.UnitTests.Seed;

public sealed class TaskManagerDbSeederTests
{
    [Fact]
    public async Task SeedAsync_CreatesDemoUserAndTasks_WhenDatabaseIsEmpty()
    {
        await using var dbContext = CreateDbContext();
        var seeder = new TaskManagerDbSeeder(dbContext, new FakeSeedPasswordHasher());

        await seeder.SeedAsync();

        var user = await dbContext.Users.SingleAsync();
        Assert.Equal(TaskManagerSeedOptions.DemoUserEmail, user.Email);
        Assert.Equal("seed::" + TaskManagerSeedOptions.DemoUserPassword, user.PasswordHash);
        Assert.Equal(3, await dbContext.Tasks.CountAsync());
    }

    [Fact]
    public async Task SeedAsync_IsIdempotent_WhenRunMultipleTimes()
    {
        await using var dbContext = CreateDbContext();
        var seeder = new TaskManagerDbSeeder(dbContext, new FakeSeedPasswordHasher());

        await seeder.SeedAsync();
        await seeder.SeedAsync();

        Assert.Equal(1, await dbContext.Users.CountAsync());
        Assert.Equal(3, await dbContext.Tasks.CountAsync());
    }

    private static TaskManagerDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<TaskManagerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TaskManagerDbContext(options);
    }

    private sealed class FakeSeedPasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            return "seed::" + password;
        }

        public bool Verify(string password, string passwordHash)
        {
            return passwordHash == Hash(password);
        }
    }
}