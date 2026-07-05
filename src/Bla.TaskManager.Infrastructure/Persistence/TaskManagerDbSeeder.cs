using Bla.TaskManager.Application.Auth;
using Bla.TaskManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bla.TaskManager.Infrastructure.Persistence;

public sealed class TaskManagerDbSeeder
{
    private readonly TaskManagerDbContext dbContext;
    private readonly IPasswordHasher passwordHasher;

    public TaskManagerDbSeeder(TaskManagerDbContext dbContext, IPasswordHasher passwordHasher)
    {
        this.dbContext = dbContext;
        this.passwordHasher = passwordHasher;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var demoUser = await dbContext.Users.SingleOrDefaultAsync(
            user => user.Email == TaskManagerSeedOptions.DemoUserEmail,
            cancellationToken);

        if (demoUser is null)
        {
            demoUser = new UserAccount
            {
                Id = Guid.NewGuid(),
                Name = TaskManagerSeedOptions.DemoUserName,
                Email = TaskManagerSeedOptions.DemoUserEmail,
                PasswordHash = passwordHasher.Hash(TaskManagerSeedOptions.DemoUserPassword)
            };

            dbContext.Users.Add(demoUser);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var hasTasks = await dbContext.Tasks.AnyAsync(task => task.UserId == demoUser.Id, cancellationToken);

        if (hasTasks)
        {
            return;
        }

        dbContext.Tasks.AddRange(
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Confirm the architecture",
                Description = "Review the Clean Architecture boundaries before the presentation.",
                Status = "Planned",
                DueDate = new DateTime(2026, 7, 7, 12, 0, 0, DateTimeKind.Utc),
                UserId = demoUser.Id
            },
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Validate authentication flow",
                Description = "Ensure login, JWT generation, and protected endpoints are working.",
                Status = "InProgress",
                DueDate = new DateTime(2026, 7, 8, 15, 30, 0, DateTimeKind.Utc),
                UserId = demoUser.Id
            },
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Prepare final demo",
                Description = "Rehearse the Angular and API flows using the seeded account.",
                Status = "Done",
                DueDate = new DateTime(2026, 7, 9, 10, 0, 0, DateTimeKind.Utc),
                UserId = demoUser.Id
            });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}