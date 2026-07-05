using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.Application.Auth;

public interface ITokenProvider
{
    string CreateToken(UserAccount user);
}