using System.Text;
using Bla.TaskManager.Application.Auth;
using Bla.TaskManager.Application.Auth.Login;
using Bla.TaskManager.Application.Auth.Register;
using Bla.TaskManager.Application.Tasks;
using Bla.TaskManager.Application.Tasks.CreateTask;
using Bla.TaskManager.Application.Tasks.DeleteTask;
using Bla.TaskManager.Application.Tasks.GetTaskById;
using Bla.TaskManager.Application.Tasks.GetTasks;
using Bla.TaskManager.Application.Tasks.UpdateTask;
using Bla.TaskManager.Infrastructure.Persistence;
using Bla.TaskManager.Infrastructure.Persistence.Repositories;
using Bla.TaskManager.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var jwtOptions = new JwtOptions();

builder.Configuration.GetSection(JwtOptions.SectionName).Bind(jwtOptions);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<TaskManagerDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()));
builder.Services.AddSingleton(jwtOptions);
builder.Services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITokenProvider, JwtTokenProvider>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<TaskManagerDbSeeder>();
builder.Services.AddScoped<LoginCommandService>();
builder.Services.AddScoped<RegisterUserCommandService>();
builder.Services.AddScoped<CreateTaskCommandService>();
builder.Services.AddScoped<DeleteTaskCommandService>();
builder.Services.AddScoped<GetTaskByIdQueryService>();
builder.Services.AddScoped<GetTasksQueryService>();
builder.Services.AddScoped<UpdateTaskCommandService>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TaskManagerDbContext>();
    dbContext.Database.EnsureCreated();
    var seeder = scope.ServiceProvider.GetRequiredService<TaskManagerDbSeeder>();
    await seeder.SeedAsync();
}

app.UseCors("Frontend");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
