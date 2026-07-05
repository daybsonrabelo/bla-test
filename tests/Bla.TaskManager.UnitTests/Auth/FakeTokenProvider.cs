using Bla.TaskManager.Application.Auth;
using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.UnitTests.Auth;

internal sealed class FakeTokenProvider : ITokenProvider
{
    public string CreateToken(UserAccount user)
    {
        return $"token-for-{user.Email}";
    }
}