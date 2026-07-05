using System.Security.Claims;
using Bla.TaskManager.Application.Auth;
using Bla.TaskManager.Application.Auth.Login;
using Bla.TaskManager.Application.Auth.Register;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bla.TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly LoginCommandService loginCommandService;
    private readonly RegisterUserCommandService registerUserCommandService;

    public AuthController(RegisterUserCommandService registerUserCommandService, LoginCommandService loginCommandService)
    {
        this.registerUserCommandService = registerUserCommandService;
        this.loginCommandService = loginCommandService;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterUserCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var response = await registerUserCommandService.RegisterAsync(command, cancellationToken);
            return CreatedAtAction(nameof(Me), response);
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(nameof(command), exception.Message);
            return ValidationProblem(ModelState);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new ProblemDetails { Title = exception.Message, Status = StatusCodes.Status409Conflict });
        }
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var response = await loginCommandService.LoginAsync(command, cancellationToken);
            return Ok(response);
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(nameof(command), exception.Message);
            return ValidationProblem(ModelState);
        }
        catch (UnauthorizedAccessException exception)
        {
            return Unauthorized(new ProblemDetails { Title = exception.Message, Status = StatusCodes.Status401Unauthorized });
        }
    }

    [HttpGet("public")]
    [AllowAnonymous]
    public ActionResult<object> Public()
    {
        return Ok(new { Message = "Public endpoint is available." });
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<object> Me()
    {
        return Ok(new
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Name = User.FindFirstValue(ClaimTypes.Name),
            Email = User.FindFirstValue(ClaimTypes.Email)
        });
    }
}